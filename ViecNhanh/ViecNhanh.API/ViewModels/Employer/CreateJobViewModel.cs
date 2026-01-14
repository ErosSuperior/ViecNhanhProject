using System.ComponentModel.DataAnnotations;

namespace ViecNhanh.API.ViewModels.Employer
{
    public class CreateJobViewModel
    {
        // Step 1: Basic Info
        [Required(ErrorMessage = "Vui lòng nhập tiêu đề công việc")]
        [StringLength(180, ErrorMessage = "Tiêu đề không được vượt quá 180 ký tự")]
        [Display(Name = "Tiêu đề công việc")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Danh mục")]
        public ulong? CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại việc")]
        [Display(Name = "Loại việc")]
        public string JobType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mô tả công việc")]
        [Display(Name = "Mô tả công việc")]
        public string Description { get; set; } = string.Empty;

        // Step 2: Compensation
        [Display(Name = "Lương tối thiểu (VND)")]
        public decimal? SalaryMin { get; set; }

        [Display(Name = "Lương tối đa (VND)")]
        public decimal? SalaryMax { get; set; }

        // Step 3: Schedule
        [Display(Name = "Thời gian bắt đầu ca")]
        [DataType(DataType.DateTime)]
        public DateTime? ShiftStart { get; set; }

        [Display(Name = "Thời gian kết thúc ca")]
        [DataType(DataType.DateTime)]
        public DateTime? ShiftEnd { get; set; }

        // Step 4: Requirements
        [Required(ErrorMessage = "Vui lòng nhập số vị trí")]
        [Range(1, 100, ErrorMessage = "Số vị trí phải từ 1 đến 100")]
        [Display(Name = "Số vị trí cần tuyển")]
        public uint PositionsAvailable { get; set; } = 1;

        [Display(Name = "Kỹ năng yêu cầu")]
        public List<ulong> RequiredSkillIds { get; set; } = new();

        // Step 5: Location
        [Display(Name = "Sử dụng địa chỉ doanh nghiệp")]
        public bool UseBusinessLocation { get; set; } = true;

        [Display(Name = "Địa chỉ tùy chỉnh")]
        public string? CustomAddress { get; set; }

        [Display(Name = "Vĩ độ")]
        public double? Latitude { get; set; }

        [Display(Name = "Kinh độ")]
        public double? Longitude { get; set; }

        // Step 6: Media
        [Display(Name = "Ảnh công việc")]
        public List<IFormFile>? Photos { get; set; }

        // Step 7: Options
        [Display(Name = "Việc làm Flash (cần tuyển gấp)")]
        public bool IsFlashJob { get; set; }

        [Display(Name = "Hạn chót Flash Job")]
        [DataType(DataType.DateTime)]
        public DateTime? FlashDeadlineAt { get; set; }

        [Display(Name = "Số ngày hết hạn")]
        [Range(1, 90, ErrorMessage = "Số ngày hết hạn phải từ 1 đến 90")]
        public int ExpiryDays { get; set; } = 30;

        // Metadata
        public List<JobCategoryViewModel> Categories { get; set; } = new();
        public List<SkillViewModel> AvailableSkills { get; set; } = new();
    }

    public class JobCategoryViewModel
    {
        public ulong Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class SkillViewModel
    {
        public ulong Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
