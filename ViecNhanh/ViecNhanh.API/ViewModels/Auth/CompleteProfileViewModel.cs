using System.ComponentModel.DataAnnotations;

namespace ViecNhanh.API.ViewModels.Auth
{
    public class CompleteProfileViewModel
    {
        // Email từ external provider (read-only, đã verify)
        public string Email { get; set; } = string.Empty;

        // Provider name (Google/Facebook)
        public string Provider { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên hiển thị")]
        [StringLength(120, ErrorMessage = "Tên không được vượt quá 120 ký tự")]
        [Display(Name = "Tên hiển thị")]
        public string DisplayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [Display(Name = "Vai trò")]
        public string Role { get; set; } = "JOB_SEEKER"; // JOB_SEEKER or EMPLOYER

        [Required(ErrorMessage = "Bạn phải chấp nhận điều khoản và chính sách")]
        [Display(Name = "Tôi đồng ý với điều khoản và chính sách")]
        public bool AcceptTerms { get; set; }

        // Hidden field để lưu external login identifier
        public string? ExternalUserId { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
