using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

/// <summary>
/// Renamed from Application to JobApplication to avoid conflict with ViecNhanh.Application namespace
/// </summary>
public class JobApplication : BaseEntity, IAggregateRoot
{
    public long JobId { get; private set; }
    public long SeekerId { get; private set; }
    
    public ApplicationStatus Status { get; private set; } = ApplicationStatus.PENDING;
    public DateTime AppliedAt { get; private set; } = DateTime.UtcNow;
    
    public string? SeekerNote { get; private set; }
    public string? EmployerNote { get; private set; }
    
    public DateTime? AcceptedAt { get; private set; }
    public DateTime? RejectedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    
    public string? SeekerNameSnapshot { get; private set; }
    public string? SeekerPhoneSnapshot { get; private set; }

    // Navigation
    public Job Job { get; private set; } = null!;
    public User Seeker { get; private set; } = null!;
    public ICollection<Review> Reviews { get; private set; } = new List<Review>();

    private JobApplication() : base() { }

    public JobApplication(long jobId, long seekerId, string? seekerNote = null)
    {
        JobId = jobId;
        SeekerId = seekerId;
        SeekerNote = seekerNote;
        Status = ApplicationStatus.PENDING;
        AppliedAt = DateTime.UtcNow;
    }

    public void SetSeekerSnapshot(string name, string? phone)
    {
        SeekerNameSnapshot = name;
        SeekerPhoneSnapshot = phone;
    }

    public void Accept(string? employerNote = null)
    {
        if (Status != ApplicationStatus.PENDING)
            throw new InvalidOperationException("Can only accept pending applications");

        Status = ApplicationStatus.ACCEPTED;
        AcceptedAt = DateTime.UtcNow;
        EmployerNote = employerNote;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(string? reason = null)
    {
        if (Status != ApplicationStatus.PENDING)
            throw new InvalidOperationException("Can only reject pending applications");

        Status = ApplicationStatus.REJECTED;
        RejectedAt = DateTime.UtcNow;
        EmployerNote = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != ApplicationStatus.PENDING)
            throw new InvalidOperationException("Can only cancel pending applications");

        Status = ApplicationStatus.CANCELLED;
        CancelledAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkNoShow()
    {
        if (Status != ApplicationStatus.ACCEPTED)
            throw new InvalidOperationException("Can only mark no-show for accepted applications");

        Status = ApplicationStatus.NO_SHOW;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status != ApplicationStatus.ACCEPTED)
            throw new InvalidOperationException("Can only complete accepted applications");

        Status = ApplicationStatus.COMPLETED;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}

