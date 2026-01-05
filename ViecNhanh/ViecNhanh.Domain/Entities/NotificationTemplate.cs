using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class NotificationTemplate : BaseEntity
{
    public string TemplateKey { get; private set; } = string.Empty;
    public string TitleTemplate { get; private set; } = string.Empty;
    public string BodyTemplate { get; private set; } = string.Empty;
    
    public NotificationType Type { get; private set; }
    public NotificationChannel Channels { get; private set; } = NotificationChannel.IN_APP;
    
    public bool IsActive { get; private set; } = true;

    private NotificationTemplate() : base() { }

    public NotificationTemplate(string templateKey, string titleTemplate, string bodyTemplate, 
                                NotificationType type, NotificationChannel channels)
    {
        if (string.IsNullOrWhiteSpace(templateKey))
            throw new ArgumentException("Template key is required", nameof(templateKey));

        TemplateKey = templateKey;
        TitleTemplate = titleTemplate;
        BodyTemplate = bodyTemplate;
        Type = type;
        Channels = channels;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}

