using System.Net.Mail;
using SocialNetwork.Domain.Common;

namespace SocialNetwork.Domain.Users;

public sealed class User
{
    public const int UsernameMaxLength = 50;
    public const int AccountNameMaxLength = 100;
    public const int EmailMaxLength = 256;
    public const int MinimumAge = 13;

    private User()
    {
    }

    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string AccountName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public bool EmailConfirmed { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;
    public Guid SecurityStamp { get; private set; }
    public Role Role { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public Gender Gender { get; private set; }
    public bool IsActive { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockoutEndsAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime LastActivityAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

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
            Role = Role.User,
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
        DateTime now)
    {
        var previousEmail = Email;

        SetProfile(username, accountName, email, dateOfBirth, gender, now);

        if (Email != previousEmail)
        {
            EmailConfirmed = false;
            RenewSecurityStamp();
        }

        LastActivityAt = now;
    }

    public void SetActive(bool isActive, DateTime now)
    {
        if (IsActive == isActive)
            return;

        IsActive = isActive;
        RenewSecurityStamp();
        LastActivityAt = now;
    }

    public void ChangeRole(Role role, DateTime now)
    {
        if (!Enum.IsDefined(role))
            throw new DomainException("Role is invalid.");

        if (Role == role)
            return;

        Role = role;
        RenewSecurityStamp();
        LastActivityAt = now;
    }

    public void ChangePassword(string passwordHash, DateTime now)
    {
        SetPasswordHash(passwordHash);
        RenewSecurityStamp();
        ResetLockout();
        LastActivityAt = now;
    }

    public void ConfirmEmail(DateTime now)
    {
        EmailConfirmed = true;
        LastActivityAt = now;
    }

    public static string NormalizeEmail(string email)
    {
        var normalized = Required(email, nameof(Email), EmailMaxLength).ToLowerInvariant();

        if (!MailAddress.TryCreate(normalized, out var address) || address.Address != normalized)
            throw new DomainException("Email is invalid.");

        return normalized;
    }

    public bool IsLockedOut(DateTime now) => LockoutEndsAt > now;

    public void RegisterFailedLogin(DateTime now, int maxAttempts, TimeSpan lockoutDuration)
    {
        if (LockoutEndsAt <= now)
            ResetLockout();

        FailedLoginAttempts++;

        if (FailedLoginAttempts >= maxAttempts)
        {
            LockoutEndsAt = now.Add(lockoutDuration);
            FailedLoginAttempts = 0;
        }
    }

    public void RegisterSuccessfulLogin(DateTime now)
    {
        ResetLockout();
        LastLoginAt = now;
        LastActivityAt = now;
    }

    private void ResetLockout()
    {
        FailedLoginAttempts = 0;
        LockoutEndsAt = null;
    }

    private void RenewSecurityStamp() => SecurityStamp = Guid.NewGuid();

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

        var today = DateOnly.FromDateTime(now);

        if (dateOfBirth > today)
            throw new DomainException("Date of birth cannot be in the future.");

        if (dateOfBirth > today.AddYears(-MinimumAge))
            throw new DomainException($"You must be at least {MinimumAge} years old.");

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
        RenewSecurityStamp();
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
}
