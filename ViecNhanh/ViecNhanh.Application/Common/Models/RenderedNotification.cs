namespace ViecNhanh.Application.Common.Models;

/// <summary>
/// Result of rendering a notification template
/// </summary>
public class RenderedNotification
{
    public string TemplateKey { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Body { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string Channels { get; set; } = null!;
}
