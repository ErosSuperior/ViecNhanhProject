using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class JobSeekerAvailability : BaseEntity
{
    public long UserId { get; private set; }
    public byte DayOfWeek { get; private set; } // 0=Sunday, 6=Saturday
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation
    public User User { get; private set; } = null!;

    private JobSeekerAvailability() : base() { }

    public JobSeekerAvailability(long userId, byte dayOfWeek, TimeSpan startTime, TimeSpan endTime)
    {
        if (dayOfWeek > 6)
            throw new ArgumentException("Day of week must be 0-6", nameof(dayOfWeek));
        
        if (startTime >= endTime)
            throw new ArgumentException("Start time must be before end time");

        UserId = userId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }

    public void Update(TimeSpan startTime, TimeSpan endTime)
    {
        if (startTime >= endTime)
            throw new ArgumentException("Start time must be before end time");

        StartTime = startTime;
        EndTime = endTime;
        UpdatedAt = DateTime.UtcNow;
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

