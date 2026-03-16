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
        [Range(-90, 90, ErrorMessage = "Vĩ độ phải nằm trong khoảng -90 đến 90")]
        public double? Latitude { get; set; }

        [Display(Name = "Kinh độ")]
        [Range(-180, 180, ErrorMessage = "Kinh độ phải nằm trong khoảng -180 đến 180")]
        public double? Longitude { get; set; }

        /// <summary>
        /// Kiểm tra xem có tọa độ hợp lệ hay không
        /// </summary>
        public bool HasValidCoordinates => Latitude.HasValue && Longitude.HasValue 
            && Latitude.Value >= -90 && Latitude.Value <= 90 
            && Longitude.Value >= -180 && Longitude.Value <= 180;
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

    /// <summary>
    /// ViewModel để cập nhật thông tin pháp lý
    /// Dữ liệu nhạy cảm sẽ được hash và mask trước khi lưu
    /// </summary>
    public class LegalInfoUpdateViewModel
    {
        [Display(Name = "Loại hình pháp lý")]
        public string? EmployerLegalType { get; set; }

        [StringLength(20, MinimumLength = 10, ErrorMessage = "Mã số thuế phải có 10-20 ký tự")]
        [RegularExpression(@"^\d{10,14}(-\d{3})?$", ErrorMessage = "Mã số thuế không hợp lệ")]
        [Display(Name = "Mã số thuế (MST)")]
        public string? TaxCode { get; set; }

        [StringLength(30, ErrorMessage = "Số ĐKKD không được vượt quá 30 ký tự")]
        [Display(Name = "Số đăng ký kinh doanh")]
        public string? BusinessRegNo { get; set; }
    }

    /// <summary>
    /// ViewModel để thêm người đại diện pháp lý
    /// CCCD sẽ được hash và mask trước khi lưu
    /// </summary>
    public class RepresentativeViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên người đại diện")]
        [StringLength(120, ErrorMessage = "Họ tên không được vượt quá 120 ký tự")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(80, ErrorMessage = "Chức vụ không được vượt quá 80 ký tự")]
        [Display(Name = "Chức vụ")]
        public string? PositionTitle { get; set; }

        [StringLength(30, ErrorMessage = "Số điện thoại không được vượt quá 30 ký tự")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [StringLength(255, ErrorMessage = "Email không được vượt quá 255 ký tự")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số CCCD")]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "Số CCCD phải có đúng 12 số")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "Số CCCD phải có đúng 12 chữ số")]
        [Display(Name = "Số CCCD")]
        public string CccdNumber { get; set; } = string.Empty;
    }

    /// <summary>
    /// ViewModel cho trang yêu cầu xác minh doanh nghiệp
    /// </summary>
    public class VerificationRequestViewModel
    {
        public string BusinessName { get; set; } = string.Empty;
        public string VerificationStatus { get; set; } = string.Empty;
        public List<VerificationDocumentViewModel> Documents { get; set; } = new();
        
        public bool IsPending => VerificationStatus == "PENDING";
        public bool IsApproved => VerificationStatus == "APPROVED";
        public bool IsRejected => VerificationStatus == "REJECTED";
        public bool CanUpload => VerificationStatus != "APPROVED" && VerificationStatus != "PENDING";
    }
}
