using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class AuditLog : BaseEntity
{
    public long? ActorUserId { get; private set; }
    public string? ActorRole { get; private set; }
    
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public long? EntityId { get; private set; }
    
    public string? Ip { get; private set; }
    public string? UserAgent { get; private set; }
    
    public string? MetadataJson { get; private set; }

    private AuditLog() : base() { }

    public AuditLog(string action, string entityType, long? entityId = null, 
                    long? actorUserId = null, string? actorRole = null,
                    string? ip = null, string? userAgent = null, string? metadataJson = null)
    {
        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("Action is required", nameof(action));
        
        if (string.IsNullOrWhiteSpace(entityType))
            throw new ArgumentException("Entity type is required", nameof(entityType));

        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        ActorUserId = actorUserId;
        ActorRole = actorRole;
        Ip = ip;
        UserAgent = userAgent;
        MetadataJson = metadataJson;
    }
}

