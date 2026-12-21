namespace SocialNetwork.Domain.Auth;

public sealed class RefreshToken
{
    public const int TokenHashLength = 64;

    private RefreshToken()
    {
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid FamilyId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public Guid? ReplacedById { get; private set; }

    public bool IsRevoked => RevokedAt.HasValue;

    public static RefreshToken Issue(Guid userId, string tokenHash, DateTime now, TimeSpan lifetime) =>
        Create(userId, Guid.CreateVersion7(), tokenHash, now, now.Add(lifetime));

    public RefreshToken Rotate(string tokenHash, DateTime now)
    {
        var next = Create(UserId, FamilyId, tokenHash, now, ExpiresAt);
        RevokedAt = now;
        ReplacedById = next.Id;
        return next;
    }

    public bool IsActive(DateTime now) => !IsRevoked && ExpiresAt > now;

    public void Revoke(DateTime now) => RevokedAt ??= now;

    private static RefreshToken Create(Guid userId, Guid familyId, string tokenHash, DateTime now, DateTime expiresAt) => new()
    {
        Id = Guid.CreateVersion7(),
        UserId = userId,
        FamilyId = familyId,
        TokenHash = tokenHash,
        CreatedAt = now,
        ExpiresAt = expiresAt
    };
}
