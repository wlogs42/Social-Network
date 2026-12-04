using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Users;

public sealed record UserResponse(
    Guid Id,
    string Username,
    string AccountName,
    string Email,
    DateOnly DateOfBirth,
    Gender Gender,
    bool IsActive,
    DateTime CreatedAt,
    DateTime LastActivityAt)
{
    public static UserResponse From(User user) => new(
        user.Id,
        user.Username,
        user.AccountName,
        user.Email,
        user.DateOfBirth,
        user.Gender,
        user.IsActive,
        user.CreatedAt,
        user.LastActivityAt);
}
