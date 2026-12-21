using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.Application.Auth;

public sealed record ConfirmEmailRequest
{
    [Required, StringLength(128)]
    public required string Token { get; init; }
}
