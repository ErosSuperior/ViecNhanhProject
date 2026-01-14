using System;
using System.Collections.Generic;

namespace ViecNhanh.API.ViewModels.Admin;

public class AdminJobsViewModel
{
    public List<JobListItem> Jobs { get; set; } = new();
    public int TotalRecords { get; set; }
    public int FilteredRecords { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)FilteredRecords / PageSize);
    
    // Filter values
    public string? SearchQuery { get; set; }
    public string? Status { get; set; }
    public string? ModerationStatus { get; set; }
}

public class JobListItem
{
    public ulong JobId { get; set; }
    public string Title { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string Status { get; set; } = null!;
    public bool IsFlash { get; set; }
    public decimal Salary { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    
    // Employer info
    public ulong EmployerId { get; set; }
    public string EmployerName { get; set; } = null!;
    public bool EmployerVerified { get; set; }
    
    // Stats
    public int ViewCount { get; set; }
    public int ApplicationCount { get; set; }
    
    // Moderation
    public bool IsFlagged { get; set; }
    public string? FlagReason { get; set; }
    
    // Dates
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
