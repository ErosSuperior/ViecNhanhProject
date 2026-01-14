using ViecNhanh.API.ViewModels.Dashboard;

namespace ViecNhanh.API.ViewModels.Applications
{
    public class MyApplicationsViewModel
    {
        public string? CurrentStatus { get; set; }
        public List<ApplicationCardViewModel> Applications { get; set; } = new();
        public Dictionary<string, int> StatusCounts { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
