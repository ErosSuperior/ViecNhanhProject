namespace ViecNhanh.API.ViewModels.Employer
{
    public class JobApplicationsViewModel
    {
        public ulong JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string? CurrentStatus { get; set; }
        public List<ApplicantViewModel> Applicants { get; set; } = new();
        public Dictionary<string, int> StatusCounts { get; set; } = new();
    }

    public class ApplicantViewModel
    {
        public ulong ApplicationId { get; set; }
        public ulong SeekerId { get; set; }
        public string SeekerName { get; set; } = string.Empty;
        public string? SeekerAvatar { get; set; }
        public bool IsVerified { get; set; }
        public decimal? TrustScore { get; set; }
        public decimal? Rating { get; set; }
        public int SkillMatchPercentage { get; set; }
        public List<SkillViewModel> Skills { get; set; } = new();
        public List<SkillViewModel> MatchingSkills { get; set; } = new();
        public string ApplicationStatus { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public string? SeekerNote { get; set; }
        public string? EmployerNote { get; set; }
    }
}
