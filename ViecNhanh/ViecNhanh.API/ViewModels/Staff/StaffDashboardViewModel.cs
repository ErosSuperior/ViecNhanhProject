namespace ViecNhanh.API.ViewModels.Staff
{
    public class StaffDashboardViewModel
    {
        public QueueCountsViewModel QueueCounts { get; set; } = new();
        public RecentActivityViewModel RecentActivity { get; set; } = new();
    }

    public class QueueCountsViewModel
    {
        public int PendingIdentityVerifications { get; set; }
        public int PendingBusinessVerifications { get; set; }
        public int PendingJobModerations { get; set; }
        public int OpenReports { get; set; }
    }

    public class RecentActivityViewModel
    {
        public List<ActivityItemViewModel> Items { get; set; } = new();
    }

    public class ActivityItemViewModel
    {
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
    }
}
