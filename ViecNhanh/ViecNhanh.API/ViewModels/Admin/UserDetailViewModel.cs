using System;
using System.Collections.Generic;

namespace ViecNhanh.API.ViewModels.Admin;

public class UserDetailViewModel
{
    // Basic Info
    public ulong UserId { get; set; }
    public string DisplayName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string Role { get; set; } = null!;
    public string Status { get; set; } = null!;
    public bool VerifiedBadge { get; set; }
    public int? TrustScore { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Profile Details
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    
    // Stats
    public int JobsPosted { get; set; } // for employers
    public int ApplicationsSubmitted { get; set; } // for job seekers
    public int ReviewsGiven { get; set; }
    public int ReviewsReceived { get; set; }
    public decimal AverageRating { get; set; }
    
    // Activity
    public DateTime? LastLoginAt { get; set; }
    public string? LastLoginIp { get; set; }
    public int LoginCount { get; set; }
    
    // Recent Activities (last 10)
    public List<UserActivity> RecentActivities { get; set; } = new();
    
    // Reports
    public int ReportsFiledByUser { get; set; }
    public int ReportsAgainstUser { get; set; }
    
    // Moderation
    public string? SuspensionReason { get; set; }
    public DateTime? SuspensionDate { get; set; }
    public string? InternalNotes { get; set; }
}

public class UserActivity
{
    public DateTime Timestamp { get; set; }
    public string Action { get; set; } = null!;
    public string? Description { get; set; }
    public string? IpAddress { get; set; }
}
