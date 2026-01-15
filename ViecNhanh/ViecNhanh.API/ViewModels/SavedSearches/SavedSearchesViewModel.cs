using System.ComponentModel.DataAnnotations;

namespace ViecNhanh.API.ViewModels.SavedSearches;

public class SavedSearchesViewModel
{
    public List<SavedSearchListItem> SavedSearches { get; set; } = new();
}

public class SavedSearchListItem
{
    public ulong Id { get; set; }
    public string Name { get; set; } = null!;
    public SearchCriteria Criteria { get; set; } = new();
    public bool NotificationEnabled { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SavedSearchDetailViewModel
{
    public ulong? Id { get; set; }
    
    [Required(ErrorMessage = "Tên tìm kiếm là bắt buộc")]
    [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
    public string Name { get; set; } = null!;

    public SearchCriteria Criteria { get; set; } = new();

    [Display(Name = "Bật thông báo khi có việc mới")]
    public bool NotificationEnabled { get; set; }
}

public class SearchCriteria
{
    public string? Keywords { get; set; }
    public ulong? CategoryId { get; set; }
    public string? JobType { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public bool? IsFlashJob { get; set; }
    public List<ulong>? SkillIds { get; set; }
}

public class ExecuteSavedSearchRequest
{
    public ulong SavedSearchId { get; set; }
}
