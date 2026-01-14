namespace ViecNhanh.API.ViewModels.Applications
{
    public class ApplicationDetailViewModel
    {
        public ulong ApplicationId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? ApplicationNote { get; set; }
        public string? EmployerNote { get; set; }

        // Job Information
        public ulong JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty;
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string SalaryDisplay { get; set; } = string.Empty;
        public string AddressText { get; set; } = string.Empty;
        public bool IsFlashJob { get; set; }
        public DateTime? FlashDeadlineAt { get; set; }

        // Employer Information
        public ulong EmployerId { get; set; }
        public string EmployerName { get; set; } = string.Empty;
        public string? EmployerPhone { get; set; }
        public string? EmployerEmail { get; set; }
        public bool EmployerVerified { get; set; }
        public decimal? EmployerRating { get; set; }
        public int? EmployerReviewCount { get; set; }

        // Timeline
        public List<TimelineItem> Timeline { get; set; } = new();

        // Actions
        public bool CanCancel { get; set; }
        public bool CanComplete { get; set; }
        public bool CanReview { get; set; }
        public bool HasReviewed { get; set; }
    }

    public class TimelineItem
    {
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string ColorClass { get; set; } = string.Empty;
    }
}
