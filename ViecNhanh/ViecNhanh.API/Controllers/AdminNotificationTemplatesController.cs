using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViecNhanh.API.ViewModels.Admin;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/notification-templates")]
public class AdminNotificationTemplatesController : Controller
{
    // Static templates for demo - in production this would come from database
    private static readonly List<NotificationTemplateListItem> _templates = new()
    {
        new() { TemplateKey = "USER_WELCOME", TemplateName = "Welcome Email", Channel = "EMAIL", Description = "Sent when new user registers", IsActive = true, UpdatedAt = DateTime.UtcNow },
        new() { TemplateKey = "JOB_POSTED", TemplateName = "Job Posted Confirmation", Channel = "EMAIL", Description = "Confirms successful job posting", IsActive = true, UpdatedAt = DateTime.UtcNow },
        new() { TemplateKey = "APPLICATION_RECEIVED", TemplateName = "Application Received", Channel = "EMAIL", Description = "Notifies employer of new application", IsActive = true, UpdatedAt = DateTime.UtcNow },
        new() { TemplateKey = "APPLICATION_STATUS", TemplateName = "Application Status Update", Channel = "EMAIL", Description = "Notifies job seeker of status change", IsActive = true, UpdatedAt = DateTime.UtcNow },
        new() { TemplateKey = "SUBSCRIPTION_EXPIRING", TemplateName = "Subscription Expiring", Channel = "EMAIL", Description = "Warns about upcoming expiry", IsActive = true, UpdatedAt = DateTime.UtcNow },
        new() { TemplateKey = "PAYMENT_SUCCESS", TemplateName = "Payment Successful", Channel = "EMAIL", Description = "Confirms successful payment", IsActive = true, UpdatedAt = DateTime.UtcNow },
        new() { TemplateKey = "IDENTITY_VERIFIED", TemplateName = "Identity Verified", Channel = "EMAIL", Description = "Confirms identity verification", IsActive = true, UpdatedAt = DateTime.UtcNow },
    };

    [HttpGet]
    public IActionResult Index()
    {
        var viewModel = new NotificationTemplatesViewModel
        {
            Templates = _templates.OrderBy(t => t.TemplateName).ToList()
        };

        return View("~/Views/Admin/NotificationTemplates.cshtml", viewModel);
    }

    [HttpGet("{key}/edit")]
    public IActionResult Edit(string key)
    {
        var template = _templates.FirstOrDefault(t => t.TemplateKey == key);
        if (template == null)
            return NotFound();

        var viewModel = new NotificationTemplateDetailViewModel
        {
            TemplateKey = template.TemplateKey,
            TemplateName = template.TemplateName,
            Description = template.Description,
            Channel = template.Channel,
            Subject = $"{template.TemplateName} - Subject",
            Body = $"Dear {{{{user_name}}}},\n\nThis is a template notification.\n\nBest regards,\nViecNhanh Team",
            IsActive = template.IsActive,
            AvailableVariables = new List<string> { "{{user_name}}", "{{email}}", "{{link}}", "{{date}}", "{{company_name}}", "{{job_title}}" }
        };

        return View("~/Views/Admin/NotificationTemplateEdit.cshtml", viewModel);
    }

    [HttpPost("{key}/save")]
    [ValidateAntiForgeryToken]
    public IActionResult Save(string key, NotificationTemplateDetailViewModel model)
    {
        TempData["SuccessMessage"] = "Template updated successfully (demo mode - changes not persisted)";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{key}/test")]
    [ValidateAntiForgeryToken]
    public IActionResult TestTemplate(string key, [FromBody] TestTemplateRequest request)
    {
        var template = _templates.FirstOrDefault(t => t.TemplateKey == key);
        if (template == null)
        {
            return Json(new { success = false, message = "Template not found" });
        }

        // Render template with test variables
        var renderedSubject = request.Subject ?? "";
        var renderedBody = request.Body ?? "";

        // Replace variables with test data
        var testVariables = new Dictionary<string, string>
        {
            { "{{user_name}}", request.TestUserName ?? "Nguyễn Văn A" },
            { "{{email}}", request.TestEmail ?? "test@example.com" },
            { "{{link}}", request.TestLink ?? "https://viecnhanh.vn/example" },
            { "{{date}}", DateTime.Now.ToString("dd/MM/yyyy") },
            { "{{company_name}}", request.TestCompanyName ?? "Công ty ABC" },
            { "{{job_title}}", request.TestJobTitle ?? "Nhân viên Part-time" },
            { "{{location}}", request.TestLocation ?? "Hồ Chí Minh" },
            { "{{salary}}", request.TestSalary ?? "15,000,000 VND" }
        };

        foreach (var variable in testVariables)
        {
            renderedSubject = renderedSubject.Replace(variable.Key, variable.Value);
            renderedBody = renderedBody.Replace(variable.Key, variable.Value);
        }

        return Json(new
        {
            success = true,
            renderedSubject = renderedSubject,
            renderedBody = renderedBody,
            channel = template.Channel
        });
    }
}

public class TestTemplateRequest
{
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public string? TestUserName { get; set; }
    public string? TestEmail { get; set; }
    public string? TestLink { get; set; }
    public string? TestCompanyName { get; set; }
    public string? TestJobTitle { get; set; }
    public string? TestLocation { get; set; }
    public string? TestSalary { get; set; }
}
