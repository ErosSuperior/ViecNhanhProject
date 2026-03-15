using ViecNhanh.API.ViewModels.Shared;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.API.ViewModels.Jobs
{
    public class JobSearchViewModel
    {
        // Filter inputs
        public string? Keyword { get; set; }
        public ulong? CategoryId { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double RadiusKm { get; set; } = 10;
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public bool? IsFlashJob { get; set; }
        public bool? VerifiedOnly { get; set; }
        public string? JobType { get; set; }
        public string ViewMode { get; set; } = "grid"; // grid, list, map
        public string SortBy { get; set; } = "date"; // date, distance, salary
        
        // Results
        public List<JobCardViewModel> Jobs { get; set; } = new();
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages { get; set; }
        
        // Metadata
        public List<JobCategory> Categories { get; set; } = new();
    }
}
