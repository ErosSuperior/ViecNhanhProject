using ViecNhanh.API.ViewModels.Shared;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.API.ViewModels.Dashboard
{
    public class JobSeekerDashboardViewModel
    {
        public UserProfileSummary UserProfile { get; set; } = new();
        public int ProfileCompletionPercentage { get; set; }
        public List<ApplicationCardViewModel> RecentApplications { get; set; } = new();
        public List<JobCardViewModel> RecommendedJobs { get; set; } = new();
        public List<JobCardViewModel> FlashJobsNearby { get; set; } = new();
        public DashboardStatsViewModel Stats { get; set; } = new();
    }

    public class UserProfileSummary
    {
        public ulong Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public bool VerifiedBadge { get; set; }
        public TrustScoreCache? TrustScore { get; set; }
    }

    public class ApplicationCardViewModel
    {
        public ulong Id { get; set; }
        public ulong JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string EmployerName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class DashboardStatsViewModel
    {
        public int PendingApplications { get; set; }
        public int AcceptedApplications { get; set; }
        public int CompletedJobs { get; set; }
        public int TotalApplications { get; set; }
    }
}
