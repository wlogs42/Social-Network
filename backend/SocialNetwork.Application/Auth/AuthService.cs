using Microsoft.Extensions.Options;
using SocialNetwork.Application.Abstractions;
using SocialNetwork.Application.Common.Exceptions;
using SocialNetwork.Application.Users;
using SocialNetwork.Domain.Auth;
using SocialNetwork.Domain.Common;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Auth;

internal sealed class AuthService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IOneTimeTokenRepository oneTimeTokens,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IAccessTokenIssuer accessTokenIssuer,
    ISecureTokenGenerator tokenGenerator,
    IEmailSender emailSender,
    AccountEmails accountEmails,
    ICurrentUser currentUser,
    IOptions<AuthOptions> options,
    TimeProvider timeProvider) : IAuthService
{
    private const string InvalidCredentials = "Invalid login or password.";
    private const string InvalidSession = "Session has expired. Please sign in again.";
    private const string InvalidLink = "The link is invalid or has expired.";

    private readonly AuthOptions _options = options.Value;

    public async Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = User.NormalizeEmail(request.Email);
        var passwordHash = passwordHasher.Hash(request.Password);
        var existing = await users.GetByEmailAsync(email, cancellationToken);

        if (existing is not null)
        {
            if (existing.IsActive)
                await emailSender.SendAsync(accountEmails.RegistrationAttempt(existing), cancellationToken);
            return;
        }

        if (await users.IsUsernameTakenAsync(request.Username.Trim(), null, cancellationToken))
            throw new ConflictException($"Username '{request.Username.Trim()}' is already taken.");

        var user = User.Create(
            request.Username,
            request.AccountName,
            email,
            passwordHash,
            request.DateOfBirth,
            request.Gender,
            Now);

        users.Add(user);
        var message = await accountEmails.PrepareEmailConfirmationAsync(user, Now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailSender.SendAsync(message, cancellationToken);
    }

    public async Task<AuthSession> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var now = Now;
        var user = await users.GetByLoginAsync(request.Login.Trim(), cancellationToken);

        if (user is null)
        {
            passwordHasher.Verify(request.Password, null);
            throw new UnauthorizedException(InvalidCredentials);
        }

        if (user.IsLockedOut(now))
            throw new UnauthorizedException("Too many failed attempts. Please try again later.");

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.RegisterFailedLogin(now, _options.MaxFailedLoginAttempts, _options.LockoutDuration);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedException(InvalidCredentials);
        }

        if (!user.IsActive)
            throw new ForbiddenException("This account has been deactivated.");

        if (!user.EmailConfirmed)
            throw new ForbiddenException("Please confirm your email address before signing in.");

        user.RegisterSuccessfulLogin(now);
        var session = StartSession(user, RefreshToken.Issue, now);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return session;
    }

    public async Task<AuthSession> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var now = Now;
        var current = await FindRefreshTokenAsync(refreshToken, cancellationToken)
            ?? throw new UnauthorizedException(InvalidSession);

        if (current.IsRevoked)
        {
            await RevokeAsync(await refreshTokens.GetActiveByFamilyAsync(current.FamilyId, cancellationToken), now, cancellationToken);
            throw new UnauthorizedException(InvalidSession);
        }

        if (!current.IsActive(now))
            throw new UnauthorizedException(InvalidSession);

        var user = await users.GetByIdAsync(current.UserId, cancellationToken);

        if (user is null || !user.IsActive || !user.EmailConfirmed || user.IsLockedOut(now))
        {
            await RevokeAsync(await refreshTokens.GetActiveByFamilyAsync(current.FamilyId, cancellationToken), now, cancellationToken);
            throw new UnauthorizedException(InvalidSession);
        }

        var session = StartSession(user, (_, hash, issuedAt, _) => current.Rotate(hash, issuedAt), now);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return session;
    }

    public async Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken)
    {
        var current = await FindRefreshTokenAsync(refreshToken, cancellationToken);

        if (current is not null)
            await RevokeAsync(await refreshTokens.GetActiveByFamilyAsync(current.FamilyId, cancellationToken), Now, cancellationToken);
    }

    public async Task LogoutEverywhereAsync(CancellationToken cancellationToken)
    {
        var user = await GetCurrentAsync(cancellationToken);
        await RevokeAsync(await refreshTokens.GetActiveByUserAsync(user.Id, cancellationToken), Now, cancellationToken);
    }

    public async Task ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        var now = Now;
        var (token, user) = await ConsumeOneTimeTokenAsync(request.Token, OneTimeTokenPurpose.EmailConfirmation, now, cancellationToken);

        user.ConfirmEmail(now);
        token.Consume(now);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ResendConfirmationAsync(EmailRequest request, CancellationToken cancellationToken)
    {
        var user = await FindByEmailAsync(request.Email, cancellationToken);

        if (user is not { IsActive: true, EmailConfirmed: false })
            return;

        var message = await accountEmails.PrepareEmailConfirmationAsync(user, Now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailSender.SendAsync(message, cancellationToken);
    }

    public async Task ForgotPasswordAsync(EmailRequest request, CancellationToken cancellationToken)
    {
        var user = await FindByEmailAsync(request.Email, cancellationToken);

        if (user is not { IsActive: true })
            return;

        var message = await accountEmails.PreparePasswordResetAsync(user, Now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailSender.SendAsync(message, cancellationToken);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var now = Now;
        var (token, user) = await ConsumeOneTimeTokenAsync(request.Token, OneTimeTokenPurpose.PasswordReset, now, cancellationToken);

        if (!user.IsActive)
            throw new DomainException(InvalidLink);

        user.ChangePassword(passwordHasher.Hash(request.NewPassword), now);
        user.ConfirmEmail(now);
        token.Consume(now);

        RevokeAll(await refreshTokens.GetActiveByUserAsync(user.Id, cancellationToken), now);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailSender.SendAsync(accountEmails.PasswordChanged(user), cancellationToken);
    }

    public async Task<AuthSession> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var now = Now;
        var user = await GetCurrentAsync(cancellationToken);

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new DomainException("Current password is incorrect.");

        if (request.CurrentPassword == request.NewPassword)
            throw new DomainException("New password must be different from the current one.");

        user.ChangePassword(passwordHasher.Hash(request.NewPassword), now);

        RevokeAll(await refreshTokens.GetActiveByUserAsync(user.Id, cancellationToken), now);
        var session = StartSession(user, RefreshToken.Issue, now);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailSender.SendAsync(accountEmails.PasswordChanged(user), cancellationToken);

        return session;
    }

    public async Task<UserResponse> GetCurrentUserAsync(CancellationToken cancellationToken) =>
        UserResponse.From(await GetCurrentAsync(cancellationToken));

    private DateTime Now => timeProvider.GetUtcNow().UtcDateTime;

    private AuthSession StartSession(User user, Func<Guid, string, DateTime, TimeSpan, RefreshToken> issueRefreshToken, DateTime now)
    {
        var secret = tokenGenerator.Generate();
        var refreshToken = issueRefreshToken(user.Id, secret.Hash, now, _options.RefreshTokenLifetime);
        refreshTokens.Add(refreshToken);

        var accessToken = accessTokenIssuer.Issue(user);

        return new AuthSession(
            UserResponse.From(user),
            accessToken.Value,
            accessToken.ExpiresAt,
            secret.Value,
            refreshToken.ExpiresAt);
    }

    private async Task<RefreshToken?> FindRefreshTokenAsync(string? refreshToken, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(refreshToken) || refreshToken.Length > 128
            ? null
            : await refreshTokens.GetByHashAsync(tokenGenerator.Hash(refreshToken), cancellationToken);

    private async Task<(OneTimeToken Token, User User)> ConsumeOneTimeTokenAsync(
        string rawToken,
        OneTimeTokenPurpose purpose,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var token = await oneTimeTokens.GetByHashAsync(tokenGenerator.Hash(rawToken), purpose, cancellationToken);

        if (token is null || !token.IsUsable(now))
            throw new DomainException(InvalidLink);

        var user = await users.GetByIdAsync(token.UserId, cancellationToken)
            ?? throw new DomainException(InvalidLink);

        return (token, user);
    }

    private async Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        try
        {
            return await users.GetByEmailAsync(User.NormalizeEmail(email), cancellationToken);
        }
        catch (DomainException)
        {
            return null;
        }
    }

    private async Task<User> GetCurrentAsync(CancellationToken cancellationToken)
    {
        var id = currentUser.Id ?? throw new UnauthorizedException(InvalidSession);
        return await users.GetByIdAsync(id, cancellationToken) ?? throw new UnauthorizedException(InvalidSession);
    }

    private async Task RevokeAsync(IEnumerable<RefreshToken> tokens, DateTime now, CancellationToken cancellationToken)
    {
        RevokeAll(tokens, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void RevokeAll(IEnumerable<RefreshToken> tokens, DateTime now)
    {
        foreach (var token in tokens)
            token.Revoke(now);
    }
}
