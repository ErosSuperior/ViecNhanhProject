using ViecNhanh.API.ViewModels.Shared;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.API.ViewModels.Jobs
{
    public class JobDetailsViewModel
    {
        public ulong Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty;
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string SalaryDisplay { get; set; } = string.Empty;
        public uint PositionsAvailable { get; set; }
        public uint PositionsFilled { get; set; }
        public bool IsFlashJob { get; set; }
        public DateTime? FlashDeadlineAt { get; set; }
        public DateTime? ShiftStart { get; set; }
        public DateTime? ShiftEnd { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
        
        // Employer Info
        public ulong EmployerId { get; set; }
        public string EmployerName { get; set; } = string.Empty;
        public string? EmployerAvatar { get; set; }
        public bool EmployerVerified { get; set; }
        public decimal? EmployerRating { get; set; }
        public TrustScoreCache? EmployerTrustScore { get; set; }
        
        // Location
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }
        
        // Skills
        public List<Skill> RequiredSkills { get; set; } = new();
        
        // Media
        public List<JobMedium> Media { get; set; } = new();
        
        // Similar Jobs
        public List<JobCardViewModel> SimilarJobs { get; set; } = new();
        
        // User-specific (if logged in)
        public bool HasApplied { get; set; }
        public int? SkillMatchPercentage { get; set; }
        public string? EstimatedCommute { get; set; }
        public bool IsSaved { get; set; }
    }
}
