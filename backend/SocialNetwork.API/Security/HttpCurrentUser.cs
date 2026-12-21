using SocialNetwork.Application.Abstractions;
using SocialNetwork.Domain.Users;
using SocialNetwork.Infrastructure.Security;

namespace SocialNetwork.API.Security;

internal sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid? Id =>
        Guid.TryParse(httpContextAccessor.HttpContext?.User.FindFirst(AuthClaims.Subject)?.Value, out var id) ? id : null;

    public bool IsAdmin => httpContextAccessor.HttpContext?.User.IsInRole(nameof(Role.Admin)) ?? false;
}
