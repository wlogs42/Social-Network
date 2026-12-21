using Microsoft.EntityFrameworkCore;
using SocialNetwork.Application.Abstractions;
using SocialNetwork.Domain.Auth;

namespace SocialNetwork.Infrastructure.Persistence.Repositories;

internal sealed class OneTimeTokenRepository(SocialNetworkDbContext context) : IOneTimeTokenRepository
{
    public Task<OneTimeToken?> GetByHashAsync(string tokenHash, OneTimeTokenPurpose purpose, CancellationToken cancellationToken) =>
        context.OneTimeTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash && t.Purpose == purpose, cancellationToken);

    public async Task<IReadOnlyList<OneTimeToken>> GetUnconsumedAsync(Guid userId, OneTimeTokenPurpose purpose, CancellationToken cancellationToken) =>
        await context.OneTimeTokens
            .Where(t => t.UserId == userId && t.Purpose == purpose && t.ConsumedAt == null)
            .ToListAsync(cancellationToken);

    public void Add(OneTimeToken token) => context.OneTimeTokens.Add(token);
}
