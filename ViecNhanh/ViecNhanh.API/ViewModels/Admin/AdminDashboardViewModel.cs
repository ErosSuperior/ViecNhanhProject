namespace ViecNhanh.API.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public DashboardStatsViewModel Stats { get; set; } = new();
        public ChartDataViewModel ChartData { get; set; } = new();
        public SystemHealthViewModel SystemHealth { get; set; } = new();
    }

    public class DashboardStatsViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalJobs { get; set; }
        public int TotalApplications { get; set; }
        public int TotalEmployers { get; set; }
        public int TotalJobSeekers { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class ChartDataViewModel
    {
        public List<ChartDataPoint> UserGrowth { get; set; } = new();
        public List<ChartDataPoint> RevenueTrend { get; set; } = new();
        public List<ChartDataPoint> JobPostingActivity { get; set; } = new();
        public Dictionary<string, int> ApplicationFunnel { get; set; } = new();
    }

    public class ChartDataPoint
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
        public decimal? DecimalValue { get; set; }
    }

    public class SystemHealthViewModel
    {
        public string DatabaseStatus { get; set; } = "UNKNOWN";
        public long DatabaseSizeBytes { get; set; }
        public int ActiveConnections { get; set; }
        public double AverageResponseTimeMs { get; set; }
        public int ErrorRatePercent { get; set; }
        public int UptimePercent { get; set; }
        public DateTime LastHealthCheck { get; set; } = DateTime.UtcNow;
        public List<SystemMetric> Metrics { get; set; } = new();
    }

    public class SystemMetric
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Status { get; set; } = "OK"; // OK, WARNING, ERROR
        public string Icon { get; set; } = string.Empty;
    }
}
