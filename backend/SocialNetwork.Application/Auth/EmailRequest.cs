using System.ComponentModel.DataAnnotations;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Auth;

public sealed record EmailRequest
{
    [Required, EmailAddress, StringLength(User.EmailMaxLength)]
    public required string Email { get; init; }
}
