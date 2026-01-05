using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.DTOs.Jobs;

public class JobDto
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public JobType JobType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string SalaryUnit { get; set; } = "VND";
    public DateTime? ShiftStart { get; set; }
    public DateTime? ShiftEnd { get; set; }
    public int PositionsAvailable { get; set; }
    public int PositionsFilled { get; set; }
    public bool IsFlashJob { get; set; }
    public DateTime? FlashDeadlineAt { get; set; }
    public JobStatus Status { get; set; }
    public LocationDto Location { get; set; } = null!;
    public double? Distance { get; set; }
    public EmployerDto Employer { get; set; } = null!;
    public List<string> RequiredSkills { get; set; } = new();
    public List<string> MediaUrls { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class EmployerDto
{
    public long Id { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public bool Verified { get; set; }
    public decimal? Rating { get; set; }
    public int TotalReviews { get; set; }
}

