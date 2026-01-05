using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class User : BaseEntity, IAggregateRoot, ISoftDelete
{
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;
    
    public UserRole Role { get; private set; }
    public UserStatus Status { get; private set; } = UserStatus.ACTIVE;
    
    public string? DisplayName { get; private set; }
    public string? AvatarUrl { get; private set; }
    
    public bool EmailVerified { get; private set; }
    public bool PhoneVerified { get; private set; }
    
    public bool VerifiedBadge { get; private set; }
    public DateTime? VerifiedAt { get; private set; }
    
    public DateTime? LastLoginAt { get; private set; }
    public string? LastLoginIp { get; private set; }
    
    public DateTime? DeletedAt { get; private set; }

    // Navigation properties
    public UserHandle? Handle { get; private set; }
    public JobSeekerProfile? JobSeekerProfile { get; private set; }
    public EmployerProfile? EmployerProfile { get; private set; }

    private User() : base() { }

    public User(string email, string passwordHash, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));
        
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required", nameof(passwordHash));

        Email = email.ToLowerInvariant();
        PasswordHash = passwordHash;
        Role = role;
        Status = UserStatus.ACTIVE;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(string? displayName, string? avatarUrl)
    {
        DisplayName = displayName;
        AvatarUrl = avatarUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePhone(string phone)
    {
        Phone = phone;
        PhoneVerified = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void VerifyEmail()
    {
        EmailVerified = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void VerifyPhone()
    {
        PhoneVerified = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void GrantVerifiedBadge()
    {
        VerifiedBadge = true;
        VerifiedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RevokeVerifiedBadge()
    {
        VerifiedBadge = false;
        VerifiedAt = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RecordLogin(string ipAddress)
    {
        LastLoginAt = DateTime.UtcNow;
        LastLoginIp = ipAddress;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Suspend()
    {
        Status = UserStatus.SUSPENDED;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reactivate()
    {
        Status = UserStatus.ACTIVE;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        Status = UserStatus.DELETED;
        DeletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Restore()
    {
        Status = UserStatus.ACTIVE;
        DeletedAt = null;
        UpdatedAt = DateTime.UtcNow;
    }
}

