using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class Report : BaseEntity, IAggregateRoot
{
    public long ReporterId { get; private set; }
    
    public ReportTargetType TargetType { get; private set; }
    public long TargetId { get; private set; }
    
    public ReportCategory Category { get; private set; }
    public string? Description { get; private set; }
    
    public ReportStatus Status { get; private set; } = ReportStatus.OPEN;
    
    public DateTime? ResolvedAt { get; private set; }
    public long? ResolvedBy { get; private set; }
    public string? ResolutionNote { get; private set; }

    // Navigation
    public User Reporter { get; private set; } = null!;
    public ICollection<ReportEvidence> Evidence { get; private set; } = new List<ReportEvidence>();

    private Report() : base() { }

    public Report(long reporterId, ReportTargetType targetType, long targetId, 
                  ReportCategory category, string? description = null)
    {
        ReporterId = reporterId;
        TargetType = targetType;
        TargetId = targetId;
        Category = category;
        Description = description;
        Status = ReportStatus.OPEN;
    }

    public void StartReview()
    {
        Status = ReportStatus.IN_REVIEW;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Resolve(long resolvedBy, string? resolutionNote = null)
    {
        Status = ReportStatus.RESOLVED;
        ResolvedAt = DateTime.UtcNow;
        ResolvedBy = resolvedBy;
        ResolutionNote = resolutionNote;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(long resolvedBy, string? reason = null)
    {
        Status = ReportStatus.REJECTED;
        ResolvedAt = DateTime.UtcNow;
        ResolvedBy = resolvedBy;
        ResolutionNote = reason;
        UpdatedAt = DateTime.UtcNow;
    }
}

