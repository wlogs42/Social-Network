using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.Application.Users;

public sealed record ChangePasswordRequest
{
    [Required, StringLength(PasswordRules.MaxLength, MinimumLength = PasswordRules.MinLength)]
    public required string NewPassword { get; init; }
}
