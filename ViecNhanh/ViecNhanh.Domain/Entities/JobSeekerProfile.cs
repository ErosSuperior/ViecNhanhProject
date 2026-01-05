using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Domain.Entities;

public class JobSeekerProfile : BaseEntity
{
    public long UserId { get; private set; }
    
    public string? Bio { get; private set; }
    public string? EducationSummary { get; private set; }
    
    public int PreferredRadiusKm { get; private set; } = 5;
    public bool IsAvailable { get; private set; } = true;
    
    public Location? BaseLocation { get; private set; } // User sets location after registration

    // Navigation
    public User User { get; private set; } = null!;
    public ICollection<JobSeekerSkill> Skills { get; private set; } = new List<JobSeekerSkill>();
    public ICollection<JobSeekerAvailability> Availability { get; private set; } = new List<JobSeekerAvailability>();

    private JobSeekerProfile() : base() { }

    public JobSeekerProfile(long userId)
    {
        UserId = userId;
        PreferredRadiusKm = 5;
        IsAvailable = true;
    }

    public void UpdateBio(string? bio)
    {
        Bio = bio;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateEducation(string? educationSummary)
    {
        EducationSummary = educationSummary;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetBaseLocation(Location location)
    {
        BaseLocation = location ?? throw new ArgumentNullException(nameof(location));
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetPreferredRadius(int radiusKm)
    {
        if (radiusKm < 1 || radiusKm > 50)
            throw new ArgumentException("Radius must be between 1 and 50 km", nameof(radiusKm));
        
        PreferredRadiusKm = radiusKm;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAvailability(bool isAvailable)
    {
        IsAvailable = isAvailable;
        UpdatedAt = DateTime.UtcNow;
    }
}

