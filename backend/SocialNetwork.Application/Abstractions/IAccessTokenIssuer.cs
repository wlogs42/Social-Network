using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Abstractions;

public sealed record AccessToken(string Value, DateTime ExpiresAt);

public interface IAccessTokenIssuer
{
    AccessToken Issue(User user);
}
