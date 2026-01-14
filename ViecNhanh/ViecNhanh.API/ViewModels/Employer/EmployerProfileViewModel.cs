using System.ComponentModel.DataAnnotations;

namespace ViecNhanh.API.ViewModels.Employer
{
    public class EmployerProfileViewModel
    {
        public string ActiveTab { get; set; } = "basic";
        
        // Tab 1: Basic Info
        public BasicInfoViewModel BasicInfo { get; set; } = new();
        
        // Tab 2: Legal Info
        public LegalInfoViewModel LegalInfo { get; set; } = new();
        
        // Tab 3: Location
        public LocationViewModel Location { get; set; } = new();
        
        // Tab 4: Verification
        public VerificationViewModel Verification { get; set; } = new();
        
        // Tab 5: Reviews
        public ReviewsViewModel Reviews { get; set; } = new();
    }

    public class BasicInfoViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên doanh nghiệp")]
        [StringLength(180, ErrorMessage = "Tên doanh nghiệp không được vượt quá 180 ký tự")]
        [Display(Name = "Tên doanh nghiệp")]
        public string BusinessName { get; set; } = string.Empty;

        [StringLength(80, ErrorMessage = "Loại hình doanh nghiệp không được vượt quá 80 ký tự")]
        [Display(Name = "Loại hình doanh nghiệp")]
        public string? BusinessType { get; set; }

        [StringLength(30, ErrorMessage = "Số điện thoại không được vượt quá 30 ký tự")]
        [Display(Name = "Số điện thoại")]
        public string? BusinessPhone { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(255, ErrorMessage = "Email không được vượt quá 255 ký tự")]
        [Display(Name = "Email doanh nghiệp")]
        public string? BusinessEmail { get; set; }

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }
    }

    public class LegalInfoViewModel
    {
        public string EmployerLegalType { get; set; } = string.Empty;
        public string? TaxCodeMasked { get; set; }
        public string? BusinessRegNoMasked { get; set; }
        public string VerificationStatus { get; set; } = string.Empty;
        public bool IsVerified => VerificationStatus == "APPROVED";
        public bool CanEdit => VerificationStatus != "APPROVED" && VerificationStatus != "PENDING";
    }

    public class LocationViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [StringLength(255, ErrorMessage = "Địa chỉ không được vượt quá 255 ký tự")]
        [Display(Name = "Địa chỉ")]
        public string AddressText { get; set; } = string.Empty;

        [Display(Name = "Vĩ độ")]
        public double? Latitude { get; set; }

        [Display(Name = "Kinh độ")]
        public double? Longitude { get; set; }
    }

    public class VerificationViewModel
    {
        public string VerificationStatus { get; set; } = string.Empty;
        public DateTime? VerifiedAt { get; set; }
        public string? VerifiedByName { get; set; }
        public List<VerificationDocumentViewModel> Documents { get; set; } = new();
    }

    public class VerificationDocumentViewModel
    {
        public ulong Id { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class ReviewsViewModel
    {
        public List<ReviewViewModel> Reviews { get; set; } = new();
        public decimal? AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }

    public class ReviewViewModel
    {
        public ulong Id { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public string? ReviewerAvatar { get; set; }
        public decimal Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
