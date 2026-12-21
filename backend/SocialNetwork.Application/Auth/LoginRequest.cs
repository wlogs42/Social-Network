using System.ComponentModel.DataAnnotations;
using SocialNetwork.Application.Users;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Auth;

public sealed record LoginRequest
{
    [Required, StringLength(User.EmailMaxLength)]
    public required string Login { get; init; }

    [Required, StringLength(PasswordRules.MaxLength)]
    public required string Password { get; init; }
}
