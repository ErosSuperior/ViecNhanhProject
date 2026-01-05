using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class TrustScoreCache : BaseEntity
{
    public long UserId { get; private set; }
    public UserRole Role { get; private set; }
    
    public int TotalReviews { get; private set; }
    public decimal? AverageRating { get; private set; }
    
    public int CompletedJobs { get; private set; }
    public int CancelledJobs { get; private set; }
    public int NoShowCount { get; private set; }
    
    public decimal TrustScore { get; private set; } = 50.00m; // 0-100
    public TrustLevel TrustLevel { get; private set; } = TrustLevel.NEUTRAL;
    
    public bool HasVerifiedBadge { get; private set; }
    public bool IsFlagged { get; private set; }
    
    public DateTime LastCalculatedAt { get; private set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; private set; } = null!;

    private TrustScoreCache() : base() { }

    public TrustScoreCache(long userId, UserRole role, bool hasVerifiedBadge = false)
    {
        UserId = userId;
        Role = role;
        HasVerifiedBadge = hasVerifiedBadge;
        TrustScore = hasVerifiedBadge ? 70.00m : 50.00m;
        TrustLevel = hasVerifiedBadge ? TrustLevel.GOOD : TrustLevel.NEUTRAL;
        LastCalculatedAt = DateTime.UtcNow;
    }

    public void RecalculateScore(int totalReviews, decimal? averageRating, 
                                  int completedJobs, int cancelledJobs, int noShowCount,
                                  bool hasVerifiedBadge)
    {
        TotalReviews = totalReviews;
        AverageRating = averageRating;
        CompletedJobs = completedJobs;
        CancelledJobs = cancelledJobs;
        NoShowCount = noShowCount;
        HasVerifiedBadge = hasVerifiedBadge;

        // Calculate weighted score
        decimal ratingScore = (averageRating ?? 0) / 5.00m * 40;
        decimal completionRate = completedJobs + cancelledJobs + noShowCount > 0
            ? (decimal)completedJobs / (completedJobs + cancelledJobs + noShowCount) * 30
            : 0;
        decimal verifiedBonus = hasVerifiedBadge ? 20 : 0;
        decimal tenureBonus = 10; // Simplified, could be based on account age

        TrustScore = ratingScore + completionRate + verifiedBonus + tenureBonus;
        TrustScore = Math.Max(0, Math.Min(100, TrustScore)); // Clamp 0-100

        // Determine trust level
        TrustLevel = TrustScore switch
        {
            >= 81 => TrustLevel.EXCELLENT,
            >= 61 => TrustLevel.GOOD,
            >= 41 => TrustLevel.NEUTRAL,
            _ => TrustLevel.LOW
        };

        LastCalculatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Flag()
    {
        IsFlagged = true;
        TrustScore = Math.Max(0, TrustScore - 20);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Unflag()
    {
        IsFlagged = false;
        UpdatedAt = DateTime.UtcNow;
    }
}

