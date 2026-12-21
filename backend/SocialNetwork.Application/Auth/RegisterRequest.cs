using System.ComponentModel.DataAnnotations;
using SocialNetwork.Application.Common.Validation;
using SocialNetwork.Application.Users;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Auth;

public sealed record RegisterRequest
{
    [Required, StringLength(User.UsernameMaxLength, MinimumLength = UsernameRules.MinLength)]
    [RegularExpression(UsernameRules.Pattern, ErrorMessage = UsernameRules.Message)]
    public required string Username { get; init; }

    [Required, StringLength(User.AccountNameMaxLength)]
    public required string AccountName { get; init; }

    [Required, EmailAddress, StringLength(User.EmailMaxLength)]
    public required string Email { get; init; }

    [Required, StrongPassword]
    public required string Password { get; init; }

    public required DateOnly DateOfBirth { get; init; }

    [EnumDataType(typeof(Gender))]
    public required Gender Gender { get; init; }
}
