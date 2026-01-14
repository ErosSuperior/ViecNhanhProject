using System;
using System.Collections.Generic;

namespace ViecNhanh.API.ViewModels.Employer;

public class EmployerAnalyticsViewModel
{
    // Time period filter
    public string Period { get; set; } = "30days"; // 7days, 30days, 90days, 1year
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    // Key Metrics
    public int TotalJobsPosted { get; set; }
    public int ActiveJobs { get; set; }
    public int TotalApplications { get; set; }
    public int AcceptedApplications { get; set; }
    public decimal AcceptanceRate { get; set; }
    public decimal AverageResponseTime { get; set; } // in hours
    
    // Trending metrics (comparison to previous period)
    public decimal ApplicationsTrend { get; set; } // percentage change
    public decimal AcceptanceRateTrend { get; set; }
    
    // Chart Data
    public List<ChartDataPoint> ApplicationsOverTime { get; set; } = new();
    public List<ChartDataPoint> JobViewsOverTime { get; set; } = new();
    public List<CategoryCount> ApplicationsByStatus { get; set; } = new();
    public List<CategoryCount> TopPerformingJobs { get; set; } = new();
    public List<CategoryCount> ApplicationsBySource { get; set; } = new();
    
    // Detailed Stats
    public int UniqueApplicants { get; set; }
    public int TotalJobViews { get; set; }
    public decimal ViewToApplicationRate { get; set; }
    public int CompletedJobs { get; set; }
    public decimal TotalSpent { get; set; }
    
    // Best performing job
    public JobPerformanceModel? BestPerformingJob { get; set; }
}

public class CategoryCount
{
    public string Category { get; set; } = null!;
    public int Count { get; set; }
    public decimal Percentage { get; set; }
    public string? Color { get; set; }
}

public class JobPerformanceModel
{
    public ulong JobId { get; set; }
    public string JobTitle { get; set; } = null!;
    public int ApplicationCount { get; set; }
    public int ViewCount { get; set; }
    public decimal ConversionRate { get; set; }
}
