using ViecNhanh.API.ViewModels.Shared;

namespace ViecNhanh.API.ViewModels.Jobs
{
    public class SavedJobsViewModel
    {
        public List<JobCardViewModel> SavedJobs { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
