using ViecNhanh.API.ViewModels.Shared;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.API.ViewModels.Home
{
    public class HomeViewModel
    {
        public List<JobCardViewModel> LatestJobs { get; set; } = new();
        public List<JobCategory> Categories { get; set; } = new();
        public HomeStatsViewModel Stats { get; set; } = new();
        public List<Slidebar> Slidebars { get; set; } = new();
    }

    public class HomeStatsViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalJobs { get; set; }
        public int TotalApplications { get; set; }
    }
}
