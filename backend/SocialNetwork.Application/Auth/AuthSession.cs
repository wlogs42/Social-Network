using SocialNetwork.Application.Users;

namespace SocialNetwork.Application.Auth;

public sealed record AuthSession(
    UserResponse User,
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);
