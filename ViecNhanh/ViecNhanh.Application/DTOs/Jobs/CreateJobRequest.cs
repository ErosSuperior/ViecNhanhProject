using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.DTOs.Jobs;

public class CreateJobRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public long? CategoryId { get; set; }
    public JobType JobType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public DateTime? ShiftStart { get; set; }
    public DateTime? ShiftEnd { get; set; }
    public int PositionsAvailable { get; set; } = 1;
    public LocationDto Location { get; set; } = null!;
    public List<long> RequiredSkillIds { get; set; } = new();
}

public class LocationDto
{
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string Address { get; set; } = string.Empty;
}

