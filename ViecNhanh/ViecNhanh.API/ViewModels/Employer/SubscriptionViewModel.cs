using System.Reflection.Metadata.Ecma335;
using VNPAY.Models;

namespace ViecNhanh.API.ViewModels.Employer
{
    public class SubscriptionViewModel
    {
        public List<PlanViewModel> Plans { get; set; } = new();
        public ulong? CurrentPlanId { get; set; }
        public DateTime? CurrentSubscriptionEndAt { get; set; }
        public List<string> FeatureKeys { get; set; } = new();

        // New: usage details for the current plan (replaces external SubscriptionUsageViewModel)
        public CurrentUsageViewModel? CurrentUsage { get; set; }

        // Backwards compatibility: many views reference `Usage` — provide an alias to CurrentUsage
        public CurrentUsageViewModel? Usage
        {
            get => CurrentUsage;
            set => CurrentUsage = value;
        }

        // New: map of feature key => definition metadata (keeps FeatureKeys as List<string> for backward compatibility)
        public Dictionary<string, FeatureDefinitionViewModel> FeatureDefinitions { get; set; } = new();

        // New: list of actual usage rows from subscription_usages (only features with usage)
        public List<UsageItemViewModel> UsageItems { get; set; } = new();
    }

    public class PlanViewModel
    {
        public ulong Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string BillingPeriod { get; set; } = string.Empty;
        public uint PeriodCount { get; set; }
        public decimal PriceVnd { get; set; }
        public string PriceDisplay => PriceVnd.ToString("N0") + " VND";
        public bool IsCurrentPlan { get; set; }
        public Dictionary<string, FeatureValueViewModel> Features { get; set; } = new();
    }

    public class FeatureValueViewModel
    {
        public string ValueType { get; set; } = string.Empty;
        public bool? ValueBool { get; set; }
        public int? ValueInt { get; set; }
        public string? ValueStr { get; set; }
        public string DisplayValue => ValueType switch
        {
            "BOOL" => ValueBool == true ? "Có" : "Không",
            "INT" => ValueInt?.ToString() ?? "0",
            "STR" => ValueStr ?? "",
            _ => ""
        };
        public string? Description { get; set; }
    }

    // New view-model that holds the canonical definition for a feature key
    public class FeatureDefinitionViewModel
    {
        public string FeatureKey { get; set; } = string.Empty;
        public string FeatureName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ValueType { get; set; } = string.Empty;
        public string? DefaultValue { get; set; }
        public bool IsActive { get; set; }
    }

    // Usage view-model for the employer page (computed from plan features + DB counts)
    public class CurrentUsageViewModel
    {
        // subscription period
        public ulong? SubscriptionId { get; set; }
        public string? PlanName { get; set; }
        public string? PlanType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public int DaysRemaining { get; set; }

        // limits & usage
        public int? JobPostsLimit { get; set; }
        public int JobPostsUsed { get; set; }
        public int JobPostsRemaining => JobPostsLimit.HasValue ? Math.Max(0, JobPostsLimit.Value - JobPostsUsed) : 0;
        public int JobPostsPercentage => JobPostsLimit.HasValue && JobPostsLimit.Value > 0 ? (int)Math.Round(JobPostsUsed / (double)JobPostsLimit.Value * 100) : 0;

        public int? FlashJobsLimit { get; set; }
        public int FlashJobsUsed { get; set; }
        public int FlashJobsRemaining => FlashJobsLimit.HasValue ? Math.Max(0, FlashJobsLimit.Value - FlashJobsUsed) : 0;
        public int FlashJobsPercentage => FlashJobsLimit.HasValue && FlashJobsLimit.Value > 0 ? (int)Math.Round(FlashJobsUsed / (double)FlashJobsLimit.Value * 100) : 0;

        public int? FeaturedJobsLimit { get; set; }     // if you use an INT cap for featured items
        public int FeaturedJobsUsed { get; set; }
        public int FeaturedJobsRemaining => FeaturedJobsLimit.HasValue ? Math.Max(0, FeaturedJobsLimit.Value - FeaturedJobsUsed) : 0;

        public int? ApplicationsLimit { get; set; }
        public int ApplicationsReceived { get; set; }
        public int ApplicationsRemaining => ApplicationsLimit.HasValue ? Math.Max(0, ApplicationsLimit.Value - ApplicationsReceived) : 0;
        public int ApplicationsPercentage => ApplicationsLimit.HasValue && ApplicationsLimit.Value > 0 ? (int)Math.Round(ApplicationsReceived / (double)ApplicationsLimit.Value * 100) : 0;

        // additional plan booleans / counts
        public int? MaxActiveJobs { get; set; }
        public bool PriorityListing { get; set; }
        public bool FeaturedBadge { get; set; }
        public bool BoostAvailable { get; set; }
        public int? BoostCountPerMonth { get; set; }
        public bool AdvancedAnalytics { get; set; }
        public bool ExportData { get; set; }
        public bool CandidateSearch { get; set; }
        public bool CustomBranding { get; set; }
        public bool CompanyPage { get; set; }
        public bool PrioritySupport { get; set; }
        public bool DedicatedAccountManager { get; set; }
        public bool AutoApply { get; set; }
        public bool PriorityApplication { get; set; }
        public bool HideProfileAds { get; set; }

        // stats
        public int ActiveJobs { get; set; }
    }

    public class CheckoutViewModel
    {
        public ulong PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public decimal PriceVnd { get; set; }
        public string PriceDisplay => PriceVnd.ToString("N0") + " VND";
        public string? CouponCode { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string FinalAmountDisplay => FinalAmount.ToString("N0") + " VND";
        public string PaymentMethod { get; set; } = "VNPAY";
    }

    // Bank Transfer QR code page view model
    public class BankTransferViewModel
    {
        public string OrderCode { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string AmountDisplay => Amount.ToString("N0") + " VND";
        public string QrCodeUrl { get; set; } = string.Empty;
        public string TransferContent { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string BankName { get; set; } = "TPBank";
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = "VIEC NHANH";
    }

    // New: single usage entry for display in the employer page
    public class UsageItemViewModel
    {
        public string FeatureKey { get; set; } = string.Empty;
        public string FeatureName { get; set; } = string.Empty;
        public int Used { get; set; }
        public int? Limit { get; set; }
        public string Unit { get; set; } = string.Empty;
    }
}
