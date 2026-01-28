namespace ViecNhanh.Application.Interfaces;

/// <summary>
/// Service for checking subscription feature limits and usage
/// </summary>
public interface ISubscriptionLimitService
{
    /// <summary>
    /// Checks if a user can use a specific feature based on their subscription plan
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <param name="featureKey">The feature key (e.g., "POST_JOBS_PER_MONTH")</param>
    /// <returns>Usage information including if the user can use the feature</returns>
    Task<FeatureUsageInfo> CanUseFeatureAsync(ulong userId, string featureKey);

    /// <summary>
    /// Gets current usage information for a feature
    /// </summary>
    Task<FeatureUsageInfo> GetFeatureUsageAsync(ulong userId, string featureKey);

    /// <summary>
    /// Increments the usage counter for a feature
    /// </summary>
    Task IncrementUsageAsync(ulong userId, string featureKey);

    /// <summary>
    /// Decrements the usage counter for a feature
    /// </summary>
    Task DecrementUsageAsync(ulong userId, string featureKey);

    /// <summary>
    /// Checks if user has a specific feature in their plan
    /// </summary>
    Task<bool> HasFeatureAsync(ulong userId, string featureKey);

    /// <summary>
    /// Gets the limit value for a feature
    /// </summary>
    Task<int?> GetFeatureValueAsync(ulong userId, string featureKey);

    /// <summary>
    /// Gets the user's active subscription info
    /// </summary>
    Task<ActiveSubscriptionInfo?> GetActiveSubscriptionAsync(ulong userId);
}

/// <summary>
/// Information about feature usage
/// </summary>
public class FeatureUsageInfo
{
    public bool HasFeature { get; set; }
    public int? Limit { get; set; }
    public int CurrentUsage { get; set; }
    public bool CanUse { get; set; }
    public string? Message { get; set; }
}

/// <summary>
/// Information about active subscription
/// </summary>
public class ActiveSubscriptionInfo
{
    public ulong SubscriptionId { get; set; }
    public ulong PlanId { get; set; }
    public string PlanName { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = null!;
}
