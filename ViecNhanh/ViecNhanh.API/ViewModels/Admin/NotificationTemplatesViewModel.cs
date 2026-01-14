namespace ViecNhanh.API.ViewModels.Admin;

public class NotificationTemplatesViewModel
{
    public List<NotificationTemplateListItem> Templates { get; set; } = new();
}

public class NotificationTemplateListItem
{
    public string TemplateKey { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string? Description { get; set; }
    public string Channel { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class NotificationTemplateDetailViewModel
{
    public string TemplateKey { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string? Description { get; set; }
    public string Channel { get; set; } = "EMAIL";
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> AvailableVariables { get; set; } = new();
}
