using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class AuthRefreshToken : BaseEntity
{
    public long UserId { get; private set; }
    
    public string TokenHash { get; private set; } = string.Empty;
    public string FamilyId { get; private set; } = string.Empty;
    public DateTime IssuedAt { get; private set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; private set; }
    
    public DateTime? RevokedAt { get; private set; }
    public string? RevokeReason { get; private set; }
    
    public string? CreatedIp { get; private set; }
    public string? UserAgent { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;

    private AuthRefreshToken() : base() { }

    public AuthRefreshToken(long userId, string tokenHash, string familyId, DateTime expiresAt, 
                            string? createdIp = null, string? userAgent = null)
    {
        UserId = userId;
        TokenHash = tokenHash;
        FamilyId = familyId;
        ExpiresAt = expiresAt;
        CreatedIp = createdIp;
        UserAgent = userAgent;
    }

    public void Revoke(string reason)
    {
        RevokedAt = DateTime.UtcNow;
        RevokeReason = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsValid() => !RevokedAt.HasValue && DateTime.UtcNow < ExpiresAt;
}

