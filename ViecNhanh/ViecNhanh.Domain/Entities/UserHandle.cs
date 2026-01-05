using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class UserHandle : BaseEntity
{
    public long UserId { get; private set; }
    public string Handle { get; private set; } = string.Empty;

    // Navigation
    public User User { get; private set; } = null!;

    private UserHandle() : base() { }

    public UserHandle(long userId, string handle)
    {
        if (string.IsNullOrWhiteSpace(handle))
            throw new ArgumentException("Handle is required", nameof(handle));
        
        if (handle.Length < 3 || handle.Length > 50)
            throw new ArgumentException("Handle must be 3-50 characters", nameof(handle));

        UserId = userId;
        Handle = handle.ToLowerInvariant();
    }
}

