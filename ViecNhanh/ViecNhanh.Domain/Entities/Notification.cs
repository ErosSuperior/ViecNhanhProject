using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class Notification : BaseEntity
{
    public long UserId { get; private set; }
    public string? TemplateKey { get; private set; }
    
    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public string? PayloadJson { get; private set; }
    
    public bool IsRead { get; private set; }
    public DateTime? ReadAt { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;

    private Notification() : base() { }

    public Notification(long userId, NotificationType type, string title, string body, 
                        string? templateKey = null, string? payloadJson = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));

        UserId = userId;
        Type = type;
        Title = title;
        Body = body;
        TemplateKey = templateKey;
        PayloadJson = payloadJson;
        IsRead = false;
    }

    public void MarkAsRead()
    {
        if (!IsRead)
        {
            IsRead = true;
            ReadAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}

