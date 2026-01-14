namespace ViecNhanh.API.ViewModels.Shared
{
    public class JobCardViewModel
    {
        public ulong Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string SalaryDisplay { get; set; } = string.Empty;
        public uint PositionsAvailable { get; set; }
        public uint PositionsFilled { get; set; }
        public bool IsFlashJob { get; set; }
        public bool EmployerVerified { get; set; }
        public double? DistanceKm { get; set; }
        public string EmployerName { get; set; } = string.Empty;
        public decimal? EmployerRating { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
