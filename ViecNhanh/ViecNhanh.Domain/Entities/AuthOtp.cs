using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class AuthOtp : BaseEntity
{
    public long? UserId { get; private set; }
    public OtpChannel Channel { get; private set; }
    public OtpPurpose Purpose { get; private set; }
    public string ToValue { get; private set; } = string.Empty;
    
    public string OtpHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? ConsumedAt { get; private set; }
    
    public int Attempts { get; private set; }
    public int MaxAttempts { get; private set; } = 5;
    
    public string? CreatedIp { get; private set; }

    private AuthOtp() : base() { }

    public AuthOtp(long? userId, OtpChannel channel, OtpPurpose purpose, string toValue, 
                   string otpHash, DateTime expiresAt, string? createdIp = null)
    {
        UserId = userId;
        Channel = channel;
        Purpose = purpose;
        ToValue = toValue;
        OtpHash = otpHash;
        ExpiresAt = expiresAt;
        CreatedIp = createdIp;
    }

    public bool CanAttempt() => Attempts < MaxAttempts && !IsExpired() && !IsConsumed();

    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;

    public bool IsConsumed() => ConsumedAt.HasValue;

    public void IncrementAttempt()
    {
        Attempts++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Consume()
    {
        ConsumedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}

