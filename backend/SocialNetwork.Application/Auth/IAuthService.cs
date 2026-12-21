using SocialNetwork.Application.Users;

namespace SocialNetwork.Application.Auth;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<AuthSession> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthSession> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
    Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken);
    Task LogoutEverywhereAsync(CancellationToken cancellationToken);
    Task ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken cancellationToken);
    Task ResendConfirmationAsync(EmailRequest request, CancellationToken cancellationToken);
    Task ForgotPasswordAsync(EmailRequest request, CancellationToken cancellationToken);
    Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken);
    Task<AuthSession> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken);
    Task<UserResponse> GetCurrentUserAsync(CancellationToken cancellationToken);
}
