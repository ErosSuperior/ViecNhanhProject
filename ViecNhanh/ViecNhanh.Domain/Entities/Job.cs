using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Domain.Entities;

public class Job : BaseEntity, IAggregateRoot, ISoftDelete
{
    public long EmployerId { get; private set; }
    public long? CategoryId { get; private set; }
    
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    
    public int PositionsAvailable { get; private set; } = 1;
    public int PositionsFilled { get; private set; } = 0;
    
    public JobType JobType { get; private set; }
    public Money? SalaryMin { get; private set; }
    public Money? SalaryMax { get; private set; }
    
    public DateTime? ShiftStart { get; private set; }
    public DateTime? ShiftEnd { get; private set; }
    
    public bool IsFlashJob { get; private set; }
    public DateTime? FlashDeadlineAt { get; private set; }
    
    public JobStatus Status { get; private set; } = JobStatus.OPEN;
    public ModerationStatus ModerationStatus { get; private set; } = ModerationStatus.NORMAL;
    public bool IsScamSuspected { get; private set; }
    
    public string? AddressText { get; private set; }
    public Location Location { get; private set; } = null!;
    
    public bool EmployerVerified { get; private set; }
    
    public DateTime? ExpiresAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    // Navigation
    public User Employer { get; private set; } = null!;
    public JobCategory? Category { get; private set; }
    public ICollection<JobRequiredSkill> RequiredSkills { get; private set; } = new List<JobRequiredSkill>();
    public ICollection<JobMedia> Media { get; private set; } = new List<JobMedia>();
    public ICollection<JobApplication> Applications { get; private set; } = new List<JobApplication>();

    private Job() : base() { }

    public Job(long employerId, string title, string description, JobType jobType, 
               Location location, int positionsAvailable, bool employerVerified)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));
        
        if (positionsAvailable < 1)
            throw new ArgumentException("Positions must be at least 1", nameof(positionsAvailable));

        EmployerId = employerId;
        Title = title;
        Description = description;
        JobType = jobType;
        Location = location ?? throw new ArgumentNullException(nameof(location));
        PositionsAvailable = positionsAvailable;
        EmployerVerified = employerVerified;
        ExpiresAt = DateTime.UtcNow.AddDays(30);
    }

    public void SetFlashJob(DateTime flashDeadlineAt)
    {
        if (flashDeadlineAt <= DateTime.UtcNow)
            throw new ArgumentException("Flash deadline must be in the future");
        
        if (flashDeadlineAt > DateTime.UtcNow.AddHours(24))
            throw new ArgumentException("Flash deadline cannot exceed 24 hours");

        IsFlashJob = true;
        FlashDeadlineAt = flashDeadlineAt;
        UpdatedAt = DateTime.UtcNow;
    }

    public void IncrementPositionsFilled()
    {
        if (PositionsFilled >= PositionsAvailable)
            throw new InvalidOperationException("Cannot fill more positions than available");

        PositionsFilled++;
        UpdatedAt = DateTime.UtcNow;

        if (PositionsFilled >= PositionsAvailable)
        {
            Close();
        }
    }

    public void Close()
    {
        Status = JobStatus.CLOSED;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Expire()
    {
        Status = JobStatus.EXPIRED;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Block()
    {
        Status = JobStatus.BLOCKED;
        UpdatedAt = DateTime.UtcNow;
    }

    public void FlagAsScam()
    {
        IsScamSuspected = true;
        ModerationStatus = ModerationStatus.UNDER_REVIEW;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        DeletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Restore()
    {
        DeletedAt = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool HasPositionsAvailable() => PositionsFilled < PositionsAvailable;
}

