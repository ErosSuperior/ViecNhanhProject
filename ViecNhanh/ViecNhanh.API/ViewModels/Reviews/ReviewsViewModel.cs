using System.ComponentModel.DataAnnotations;

namespace ViecNhanh.API.ViewModels.Reviews
{
    public class ReviewsViewModel
    {
        public List<ReviewItemViewModel> Reviews { get; set; } = new();
        public int TotalCount { get; set; }
        public decimal? AverageRating { get; set; }
        public Dictionary<int, int> RatingDistribution { get; set; } = new();
    }

    public class ReviewItemViewModel
    {
        public ulong Id { get; set; }
        public ulong ReviewerId { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public string? ReviewerAvatar { get; set; }
        public bool ReviewerVerified { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
        public ulong? JobId { get; set; }
        public string? JobTitle { get; set; }
    }

    public class CreateReviewViewModel
    {
        public ulong ApplicationId { get; set; }
        public ulong ToUserId { get; set; }
        public string ToUserName { get; set; } = string.Empty;
        public ulong? JobId { get; set; }
        public string? JobTitle { get; set; }
        
        [Required(ErrorMessage = "Vui lòng chọn đánh giá")]
        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao")]
        public int Rating { get; set; }
        
        [StringLength(1000, ErrorMessage = "Nhận xét không được quá 1000 ký tự")]
        public string? Comment { get; set; }
    }
}
