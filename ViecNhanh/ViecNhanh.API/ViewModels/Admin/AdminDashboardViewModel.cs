namespace ViecNhanh.API.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public DashboardStatsViewModel Stats { get; set; } = new();
        public ChartDataViewModel ChartData { get; set; } = new();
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
}
