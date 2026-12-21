using SocialNetwork.Domain.Auth;

namespace SocialNetwork.Application.Abstractions;

public interface IOneTimeTokenRepository
{
    Task<OneTimeToken?> GetByHashAsync(string tokenHash, OneTimeTokenPurpose purpose, CancellationToken cancellationToken);
    Task<IReadOnlyList<OneTimeToken>> GetUnconsumedAsync(Guid userId, OneTimeTokenPurpose purpose, CancellationToken cancellationToken);
    void Add(OneTimeToken token);
}
