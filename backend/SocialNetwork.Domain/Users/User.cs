using System.Net.Mail;
using SocialNetwork.Domain.Common;

namespace SocialNetwork.Domain.Users;

public sealed class User
{
    public const int UsernameMaxLength = 50;
    public const int AccountNameMaxLength = 100;
    public const int EmailMaxLength = 256;

    private User()
    {
    }

    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string AccountName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateOnly DateOfBirth { get; private set; }
    public Gender Gender { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime LastActivityAt { get; private set; }

    public static User Create(
        string username,
        string accountName,
        string email,
        string passwordHash,
        DateOnly dateOfBirth,
        Gender gender,
        DateTime now)
    {
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            IsActive = true,
            CreatedAt = now,
            LastActivityAt = now
        };

        user.SetProfile(username, accountName, email, dateOfBirth, gender, now);
        user.SetPasswordHash(passwordHash);

        return user;
    }

    public void UpdateProfile(
        string username,
        string accountName,
        string email,
        DateOnly dateOfBirth,
        Gender gender,
        bool isActive,
        DateTime now)
    {
        SetProfile(username, accountName, email, dateOfBirth, gender, now);
        IsActive = isActive;
        LastActivityAt = now;
    }

    public void ChangePassword(string passwordHash, DateTime now)
    {
        SetPasswordHash(passwordHash);
        LastActivityAt = now;
    }

    private void SetProfile(
        string username,
        string accountName,
        string email,
        DateOnly dateOfBirth,
        Gender gender,
        DateTime now)
    {
        Username = Required(username, nameof(Username), UsernameMaxLength);
        AccountName = Required(accountName, nameof(AccountName), AccountNameMaxLength);
        Email = NormalizeEmail(email);

        if (dateOfBirth > DateOnly.FromDateTime(now))
            throw new DomainException("Date of birth cannot be in the future.");

        if (!Enum.IsDefined(gender))
            throw new DomainException("Gender is invalid.");

        DateOfBirth = dateOfBirth;
        Gender = gender;
    }

    private void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash is required.");

        PasswordHash = passwordHash;
    }

    private static string Required(string value, string field, int maxLength)
    {
        var trimmed = value?.Trim() ?? string.Empty;

        if (trimmed.Length == 0)
            throw new DomainException($"{field} is required.");

        if (trimmed.Length > maxLength)
            throw new DomainException($"{field} must be at most {maxLength} characters.");

        return trimmed;
    }

    private static string NormalizeEmail(string email)
    {
        var normalized = Required(email, nameof(Email), EmailMaxLength).ToLowerInvariant();

        if (!MailAddress.TryCreate(normalized, out var address) || address.Address != normalized)
            throw new DomainException("Email is invalid.");

        return normalized;
    }
}
