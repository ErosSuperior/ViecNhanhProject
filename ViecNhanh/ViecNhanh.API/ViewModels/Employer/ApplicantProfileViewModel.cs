using System;
using System.Collections.Generic;

namespace ViecNhanh.API.ViewModels.Employer;

public class ApplicantProfileViewModel
{
    // Applicant basic info
    public ulong ApplicantId { get; set; }
    public string DisplayName { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public DateTime? DateOfBirth { get; set; }
    
    // Trust & Verification
    public bool IsVerified { get; set; }
    public int TrustScore { get; set; }
    public string TrustLevel { get; set; } = null!;
    public uint TotalReviews { get; set; }
    public decimal? AverageRating { get; set; }
    
    // Skills
    public List<ApplicantSkillModel> Skills { get; set; } = new();
    
    // Work History (completed jobs)
    public List<WorkHistoryModel> WorkHistory { get; set; } = new();
    
    // Reviews from employers
    public List<ApplicantReviewModel> Reviews { get; set; } = new();
    
    // Current application context (if viewing from application)
    public ulong? ApplicationId { get; set; }
    public string? ApplicationStatus { get; set; }
    public string? SeekerNote { get; set; }
    public DateTime? AppliedAt { get; set; }
    
    // Stats
    public int CompletedJobs { get; set; }
    public int CancelledJobs { get; set; }
    public decimal CompletionRate { get; set; }
}

public class ApplicantSkillModel
{
    public string SkillName { get; set; } = null!;
    public string Level { get; set; } = null!;
    public DateTime AddedAt { get; set; }
}

public class WorkHistoryModel
{
    public ulong JobId { get; set; }
    public string JobTitle { get; set; } = null!;
    public string EmployerName { get; set; } = null!;
    public DateTime CompletedAt { get; set; }
    public decimal? SalaryEarned { get; set; }
    public bool WasReviewed { get; set; }
    public byte? EmployerRating { get; set; }
}

public class ApplicantReviewModel
{
    public ulong JobId { get; set; }
    public string JobTitle { get; set; } = null!;
    public string EmployerName { get; set; } = null!;
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
