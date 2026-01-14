using ViecNhanh.API.ViewModels.Dashboard;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.API.ViewModels.Employer
{
    public class EmployerDashboardViewModel
    {
        public EmployerProfileSummary Profile { get; set; } = new();
        public List<JobSummaryViewModel> ActiveJobs { get; set; } = new();
        public List<ApplicationCardViewModel> RecentApplications { get; set; } = new();
        public SubscriptionInfoViewModel? Subscription { get; set; }
        public DashboardStatsViewModel Stats { get; set; } = new();
        public ChartDataViewModel ChartData { get; set; } = new();
    }

    public class EmployerProfileSummary
    {
        public ulong Id { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string? BusinessType { get; set; }
        public string VerificationStatus { get; set; } = string.Empty;
        public bool IsVerified => VerificationStatus == "APPROVED";
    }

    public class JobSummaryViewModel
    {
        public ulong Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public uint PositionsAvailable { get; set; }
        public uint PositionsFilled { get; set; }
        public int ApplicationsCount { get; set; }
        public int PendingApplicationsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    public class SubscriptionInfoViewModel
    {
        public ulong PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public DateTime? ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        public Dictionary<string, UsageInfoViewModel> FeatureUsage { get; set; } = new();
    }

    public class UsageInfoViewModel
    {
        public int Used { get; set; }
        public int Limit { get; set; }
        public int Remaining => Limit - Used;
        public double Percentage => Limit > 0 ? (double)Used / Limit * 100 : 0;
    }

    public class ChartDataViewModel
    {
        public List<ChartDataPoint> ApplicationsTrend { get; set; } = new();
        public List<ChartDataPoint> JobViews { get; set; } = new();
        public Dictionary<string, int> ApplicationStatusDistribution { get; set; } = new();
    }

    public class ChartDataPoint
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
        public DateTime Date { get; set; }
    }
}
