using System.ComponentModel.DataAnnotations;
using SocialNetwork.Application.Common.Validation;
using SocialNetwork.Application.Users;

namespace SocialNetwork.Application.Auth;

public sealed record ChangePasswordRequest
{
    [Required, StringLength(PasswordRules.MaxLength)]
    public required string CurrentPassword { get; init; }

    [Required, StrongPassword]
    public required string NewPassword { get; init; }
}
