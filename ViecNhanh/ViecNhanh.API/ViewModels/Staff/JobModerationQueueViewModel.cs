namespace ViecNhanh.API.ViewModels.Staff
{
    public class JobModerationQueueViewModel
    {
        public List<JobModerationItemViewModel> PendingJobs { get; set; } = new();
    }

    public class JobModerationItemViewModel
    {
        public ulong Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string EmployerName { get; set; } = string.Empty;
        public string? EmployerEmail { get; set; }
        public DateTime CreatedAt { get; set; }
        public string WaitTime { get; set; } = string.Empty;
        public string? RejectionReason { get; set; }
    }

    public class JobModerationDetailViewModel
    {
        public ulong Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? JobType { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string? AddressText { get; set; }
        public ulong EmployerId { get; set; }
        public string EmployerName { get; set; } = string.Empty;
        public string? EmployerEmail { get; set; }
        public bool EmployerVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<JobMediumViewModel> Media { get; set; } = new();
    }

    public class JobMediumViewModel
    {
        public ulong Id { get; set; }
        public string MediaType { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}
