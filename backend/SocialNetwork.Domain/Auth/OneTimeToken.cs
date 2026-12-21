namespace SocialNetwork.Domain.Auth;

public sealed class OneTimeToken
{
    private OneTimeToken()
    {
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public OneTimeTokenPurpose Purpose { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? ConsumedAt { get; private set; }

    public static OneTimeToken Issue(
        Guid userId,
        OneTimeTokenPurpose purpose,
        string tokenHash,
        DateTime now,
        TimeSpan lifetime) => new()
    {
        Id = Guid.CreateVersion7(),
        UserId = userId,
        Purpose = purpose,
        TokenHash = tokenHash,
        CreatedAt = now,
        ExpiresAt = now.Add(lifetime)
    };

    public bool IsUsable(DateTime now) => ConsumedAt is null && ExpiresAt > now;

    public void Consume(DateTime now) => ConsumedAt ??= now;
}
