using SocialNetwork.Application.Abstractions;
using SocialNetwork.Application.Auth;
using SocialNetwork.Application.Common.Exceptions;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Users;

internal sealed class UserService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IEmailSender emailSender,
    AccountEmails accountEmails,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IUserService
{
    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var all = await users.GetAllAsync(cancellationToken);
        return all.Select(UserResponse.From).ToList();
    }

    public async Task<UserResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await GetRequiredAsync(id, cancellationToken);
        return UserResponse.From(user);
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        EnsureAdmin();
        await EnsureUniqueAsync(request.Username, request.Email, null, cancellationToken);

        var now = Now;
        var user = User.Create(
            request.Username,
            request.AccountName,
            request.Email,
            passwordHasher.Hash(request.Password),
            request.DateOfBirth,
            request.Gender,
            now);

        users.Add(user);
        var message = await accountEmails.PrepareEmailConfirmationAsync(user, now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailSender.SendAsync(message, cancellationToken);

        return UserResponse.From(user);
    }

    public async Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        EnsureCanManage(id);

        var user = await GetRequiredAsync(id, cancellationToken);
        await EnsureUniqueAsync(request.Username, request.Email, id, cancellationToken);

        var now = Now;
        var previousEmail = user.Email;
        var previousStamp = user.SecurityStamp;

        user.UpdateProfile(
            request.Username,
            request.AccountName,
            request.Email,
            request.DateOfBirth,
            request.Gender,
            now);

        ApplyAdministrativeChanges(user, request, now);

        var message = user.Email != previousEmail
            ? await accountEmails.PrepareEmailConfirmationAsync(user, now, cancellationToken)
            : null;

        if (user.SecurityStamp != previousStamp)
            await RevokeSessionsAsync(user.Id, now, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (message is not null)
            await emailSender.SendAsync(message, cancellationToken);

        return UserResponse.From(user);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        EnsureCanManage(id);

        var user = await GetRequiredAsync(id, cancellationToken);

        users.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private DateTime Now => timeProvider.GetUtcNow().UtcDateTime;

    private bool IsSelf(Guid id) => currentUser.Id == id;

    private void EnsureAdmin()
    {
        if (!currentUser.IsAdmin)
            throw new ForbiddenException("Only administrators can perform this action.");
    }

    private void EnsureCanManage(Guid id)
    {
        if (!IsSelf(id) && !currentUser.IsAdmin)
            throw new ForbiddenException("You can only manage your own account.");
    }

    private void ApplyAdministrativeChanges(User user, UpdateUserRequest request, DateTime now)
    {
        var changesActivity = request.IsActive is { } active && active != user.IsActive;
        var changesRole = request.Role is { } role && role != user.Role;

        if (!changesActivity && !changesRole)
            return;

        EnsureAdmin();

        if (IsSelf(user.Id))
            throw new ForbiddenException("You cannot change the status or role of your own account.");

        if (changesActivity)
            user.SetActive(request.IsActive!.Value, now);

        if (changesRole)
            user.ChangeRole(request.Role!.Value, now);
    }

    private async Task RevokeSessionsAsync(Guid userId, DateTime now, CancellationToken cancellationToken)
    {
        foreach (var token in await refreshTokens.GetActiveByUserAsync(userId, cancellationToken))
            token.Revoke(now);
    }

    private async Task<User> GetRequiredAsync(Guid id, CancellationToken cancellationToken) =>
        await users.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(nameof(User), id);

    private async Task EnsureUniqueAsync(string username, string email, Guid? exceptId, CancellationToken cancellationToken)
    {
        if (await users.IsUsernameTakenAsync(username.Trim(), exceptId, cancellationToken))
            throw new ConflictException($"Username '{username.Trim()}' is already taken.");

        if (await users.IsEmailTakenAsync(email.Trim().ToLowerInvariant(), exceptId, cancellationToken))
            throw new ConflictException($"Email '{email.Trim()}' is already registered.");
    }
}
