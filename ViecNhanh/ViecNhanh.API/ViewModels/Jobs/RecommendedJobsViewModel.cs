using System;
using System.Collections.Generic;

namespace ViecNhanh.API.ViewModels.Jobs;

public class RecommendedJobsViewModel
{
    public List<RecommendedJobModel> FeaturedJobs { get; set; } = new();
    public List<RecommendedJobModel> SkillMatchJobs { get; set; } = new();
    public List<RecommendedJobModel> LocationMatchJobs { get; set; } = new();
    public List<RecommendedJobModel> RecentViewedJobs { get; set; } = new();
    
    // User context
    public string? UserName { get; set; }
    public List<string> UserSkills { get; set; } = new();
    public string? PreferredLocation { get; set; }
    public string? PreferredJobType { get; set; }
}

public class RecommendedJobModel
{
    public ulong JobId { get; set; }
    public string Title { get; set; } = null!;
    public string? CompanyName { get; set; }
    public string? CompanyLogo { get; set; }
    public string? Location { get; set; }
    public string JobType { get; set; } = null!;
    public string? SalaryRange { get; set; }
    public bool IsFlashJob { get; set; }
    public bool IsVerified { get; set; }
    public DateTime PostedAt { get; set; }
    
    // Matching scores
    public int SkillMatchPercentage { get; set; }
    public double? DistanceKm { get; set; }
    public List<string> MatchedSkills { get; set; } = new();
    public string MatchReason { get; set; } = null!;
    
    // Stats
    public int ApplicantCount { get; set; }
    public int? TrustScore { get; set; }
}
