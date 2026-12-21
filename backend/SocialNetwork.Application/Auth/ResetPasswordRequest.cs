using System.ComponentModel.DataAnnotations;
using SocialNetwork.Application.Common.Validation;

namespace SocialNetwork.Application.Auth;

public sealed record ResetPasswordRequest
{
    [Required, StringLength(128)]
    public required string Token { get; init; }

    [Required, StrongPassword]
    public required string NewPassword { get; init; }
}
