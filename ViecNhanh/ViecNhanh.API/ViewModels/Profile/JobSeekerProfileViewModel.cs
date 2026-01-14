using System.ComponentModel.DataAnnotations;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.API.ViewModels.Profile
{
    public class JobSeekerProfileViewModel
    {
        // Basic Info (Tab 1)
        public BasicInfoViewModel BasicInfo { get; set; } = new();
        
        // Skills (Tab 2)
        public SkillsViewModel Skills { get; set; } = new();
        
        // Availability (Tab 3)
        public AvailabilityViewModel Availability { get; set; } = new();
        
        // Location (Tab 4)
        public LocationViewModel Location { get; set; } = new();
        
        // Work History (Tab 5)
        public WorkHistoryViewModel WorkHistory { get; set; } = new();
        
        public string ActiveTab { get; set; } = "basic";
        public bool UserVerifiedBadge { get; set; }
    }

    public class BasicInfoViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên hiển thị")]
        [StringLength(120, ErrorMessage = "Tên không được vượt quá 120 ký tự")]
        [Display(Name = "Tên hiển thị")]
        public string DisplayName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public string? AvatarUrl { get; set; }

        [Display(Name = "Giới thiệu bản thân")]
        [StringLength(1000, ErrorMessage = "Giới thiệu không được vượt quá 1000 ký tự")]
        public string? Bio { get; set; }

        [Display(Name = "Học vấn")]
        [StringLength(255, ErrorMessage = "Học vấn không được vượt quá 255 ký tự")]
        public string? EducationSummary { get; set; }
    }

    public class SkillsViewModel
    {
        public List<Skill> AvailableSkills { get; set; } = new();
        public List<UserSkillViewModel> UserSkills { get; set; } = new();
    }

    public class UserSkillViewModel
    {
        public ulong SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public byte? Level { get; set; }
        public string LevelDisplay { get; set; } = "BEGINNER";
    }

    public class AvailabilityViewModel
    {
        public List<AvailabilitySlotViewModel> Slots { get; set; } = new();
    }

    public class AvailabilitySlotViewModel
    {
        public byte DayOfWeek { get; set; }
        public string DayName { get; set; } = string.Empty;
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public bool IsActive { get; set; }
    }

    public class LocationViewModel
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }
        
        [Range(1, 50, ErrorMessage = "Bán kính phải từ 1 đến 50 km")]
        [Display(Name = "Bán kính tìm việc (km)")]
        public int PreferredRadiusKm { get; set; } = 10;
    }

    public class WorkHistoryViewModel
    {
        public List<CompletedApplicationViewModel> CompletedApplications { get; set; } = new();
        public List<ReviewViewModel> Reviews { get; set; } = new();
    }

    public class CompletedApplicationViewModel
    {
        public ulong Id { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string EmployerName { get; set; } = string.Empty;
        public DateTime CompletedAt { get; set; }
    }

    public class ReviewViewModel
    {
        public ulong Id { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
