using System.ComponentModel.DataAnnotations;

namespace ViecNhanh.API.ViewModels.Profile
{
    public class VerifyIdentityViewModel
    {
        public int CurrentStep { get; set; } = 1;
        public int TotalSteps { get; set; } = 5;
        public string? VerificationStatus { get; set; }
        public ulong? CitizenIdentityId { get; set; }
        
        // Step 2: File Uploads
        public FileUploadsViewModel FileUploads { get; set; } = new();
        
        // Step 3: Information Entry
        public IdentityInfoViewModel IdentityInfo { get; set; } = new();
    }

    public class FileUploadsViewModel
    {
        public string? CccdFrontUrl { get; set; }
        public string? CccdBackUrl { get; set; }
        public string? PortraitUrl { get; set; }
        public string? SelfieUrl { get; set; }
        
        public bool HasCccdFront => !string.IsNullOrEmpty(CccdFrontUrl);
        public bool HasCccdBack => !string.IsNullOrEmpty(CccdBackUrl);
        public bool HasPortrait => !string.IsNullOrEmpty(PortraitUrl);
        public bool HasSelfie => !string.IsNullOrEmpty(SelfieUrl);
        
        public bool AllUploaded => HasCccdFront && HasCccdBack && HasPortrait && HasSelfie;
    }

    public class IdentityInfoViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(120, ErrorMessage = "Họ tên không được vượt quá 120 ký tự")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập ngày sinh")]
        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn giới tính")]
        [Display(Name = "Giới tính")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập quốc tịch")]
        [StringLength(50, ErrorMessage = "Quốc tịch không được vượt quá 50 ký tự")]
        [Display(Name = "Quốc tịch")]
        public string Nationality { get; set; } = "Việt Nam";

        [Required(ErrorMessage = "Vui lòng nhập số CCCD")]
        [StringLength(12, MinimumLength = 9, ErrorMessage = "Số CCCD phải từ 9 đến 12 ký tự")]
        [Display(Name = "Số CCCD")]
        public string CccdNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập quê quán")]
        [StringLength(255, ErrorMessage = "Quê quán không được vượt quá 255 ký tự")]
        [Display(Name = "Quê quán")]
        public string PlaceOfOrigin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nơi thường trú")]
        [StringLength(255, ErrorMessage = "Nơi thường trú không được vượt quá 255 ký tự")]
        [Display(Name = "Nơi thường trú")]
        public string PlaceOfResidence { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập ngày cấp")]
        [Display(Name = "Ngày cấp")]
        [DataType(DataType.Date)]
        public DateOnly IssueDate { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nơi cấp")]
        [StringLength(120, ErrorMessage = "Nơi cấp không được vượt quá 120 ký tự")]
        [Display(Name = "Nơi cấp")]
        public string IssuePlace { get; set; } = string.Empty;
    }
}
