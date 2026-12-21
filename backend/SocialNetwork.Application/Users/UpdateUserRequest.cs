using System.ComponentModel.DataAnnotations;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Users;

public sealed record UpdateUserRequest
{
    [Required, StringLength(User.UsernameMaxLength, MinimumLength = UsernameRules.MinLength)]
    [RegularExpression(UsernameRules.Pattern, ErrorMessage = UsernameRules.Message)]
    public required string Username { get; init; }

    [Required, StringLength(User.AccountNameMaxLength)]
    public required string AccountName { get; init; }

    [Required, EmailAddress, StringLength(User.EmailMaxLength)]
    public required string Email { get; init; }

    public required DateOnly DateOfBirth { get; init; }

    [EnumDataType(typeof(Gender))]
    public required Gender Gender { get; init; }

    public bool? IsActive { get; init; }

    [EnumDataType(typeof(Role))]
    public Role? Role { get; init; }
}
