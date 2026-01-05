using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class AuthLoginAttempt : BaseEntity
{
    public string? Email { get; private set; }
    public long? UserId { get; private set; }
    public string Ip { get; private set; } = string.Empty;
    public bool Success { get; private set; }

    private AuthLoginAttempt() : base() { }

    public AuthLoginAttempt(string ip, bool success, string? email = null, long? userId = null)
    {
        if (string.IsNullOrWhiteSpace(ip))
            throw new ArgumentException("IP is required", nameof(ip));

        Ip = ip;
        Success = success;
        Email = email;
        UserId = userId;
    }
}

