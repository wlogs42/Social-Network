using SocialNetwork.Application.Users;

namespace SocialNetwork.API.Contracts;

public sealed record AuthResponse(string AccessToken, DateTime ExpiresAt, UserResponse User);
