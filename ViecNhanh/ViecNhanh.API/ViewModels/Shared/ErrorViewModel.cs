namespace ViecNhanh.API.ViewModels.Shared
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
        public string? ErrorMessage { get; set; }
        public int? StatusCode { get; set; }
    }
}
