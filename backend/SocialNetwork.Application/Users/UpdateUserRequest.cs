using System.ComponentModel.DataAnnotations;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Users;

public sealed record UpdateUserRequest
{
    [Required, StringLength(User.UsernameMaxLength)]
    public required string Username { get; init; }

    [Required, StringLength(User.AccountNameMaxLength)]
    public required string AccountName { get; init; }

    [Required, EmailAddress, StringLength(User.EmailMaxLength)]
    public required string Email { get; init; }

    public required DateOnly DateOfBirth { get; init; }

    [EnumDataType(typeof(Gender))]
    public required Gender Gender { get; init; }

    public required bool IsActive { get; init; }
}
