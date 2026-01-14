using System;

namespace ViecNhanh.API.ViewModels.Subscription;

public class SubscriptionUsageViewModel
{
    // Current subscription
    public ulong? SubscriptionId { get; set; }
    public string? PlanName { get; set; }
    public string? PlanType { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; }
    public int DaysRemaining { get; set; }
    
    // Usage limits and current usage
    public int? JobPostsLimit { get; set; }
    public int JobPostsUsed { get; set; }
    public int JobPostsRemaining => (JobPostsLimit ?? 0) - JobPostsUsed;
    public int JobPostsPercentage => JobPostsLimit.HasValue && JobPostsLimit.Value > 0 
        ? (int)((double)JobPostsUsed / JobPostsLimit.Value * 100) 
        : 0;
    
    public int? FlashJobsLimit { get; set; }
    public int FlashJobsUsed { get; set; }
    public int FlashJobsRemaining => (FlashJobsLimit ?? 0) - FlashJobsUsed;
    public int FlashJobsPercentage => FlashJobsLimit.HasValue && FlashJobsLimit.Value > 0 
        ? (int)((double)FlashJobsUsed / FlashJobsLimit.Value * 100) 
        : 0;
    
    public int? FeaturedJobsLimit { get; set; }
    public int FeaturedJobsUsed { get; set; }
    public int FeaturedJobsRemaining => (FeaturedJobsLimit ?? 0) - FeaturedJobsUsed;
    public int FeaturedJobsPercentage => FeaturedJobsLimit.HasValue && FeaturedJobsLimit.Value > 0 
        ? (int)((double)FeaturedJobsUsed / FeaturedJobsLimit.Value * 100) 
        : 0;
    
    public int? ApplicationsLimit { get; set; }
    public int ApplicationsReceived { get; set; }
    public int ApplicationsRemaining => (ApplicationsLimit ?? 0) - ApplicationsReceived;
    public int ApplicationsPercentage => ApplicationsLimit.HasValue && ApplicationsLimit.Value > 0 
        ? (int)((double)ApplicationsReceived / ApplicationsLimit.Value * 100) 
        : 0;
    
    // Features
    public bool HasSearchFilter { get; set; }
    public bool HasAnalytics { get; set; }
    public bool HasPrioritySupport { get; set; }
    public bool HasVerifiedBadge { get; set; }
    
    // Upgrade options
    public bool CanUpgrade { get; set; }
    public string? NextPlanName { get; set; }
    public decimal? NextPlanPrice { get; set; }
    
    // Stats
    public int ActiveJobs { get; set; }
    public int TotalApplications { get; set; }
    public decimal TotalSpent { get; set; }
}
