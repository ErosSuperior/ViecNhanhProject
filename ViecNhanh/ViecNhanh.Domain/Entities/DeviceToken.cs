using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class DeviceToken : BaseEntity
{
    public long UserId { get; private set; }
    public DevicePlatform Platform { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public DateTime? LastSeenAt { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;

    private DeviceToken() : base() { }

    public DeviceToken(long userId, DevicePlatform platform, string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Token is required", nameof(token));

        UserId = userId;
        Platform = platform;
        Token = token;
    }

    public void UpdateLastSeen()
    {
        LastSeenAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}

