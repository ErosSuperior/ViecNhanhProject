using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Common.Models;
using ViecNhanh.Application.Interfaces;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Services;

/// <summary>
/// Renders notification templates by replacing {{variable}} placeholders with actual values
/// </summary>
public partial class NotificationTemplateRenderer : INotificationTemplateRenderer
{
    private readonly AppDbContext _context;

    // Regex pattern to match {{variableName}} placeholders
    [GeneratedRegex(@"\{\{(\w+)\}\}", RegexOptions.Compiled)]
    private static partial Regex VariablePattern();

    public NotificationTemplateRenderer(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<RenderedNotification?> RenderAsync(string templateKey, Dictionary<string, string> variables)
    {
        var template = await _context.NotificationTemplates
            .FirstOrDefaultAsync(t => t.TemplateKey == templateKey && t.IsActive == true);

        if (template == null)
            return null;

        return new RenderedNotification
        {
            TemplateKey = template.TemplateKey,
            Title = RenderString(template.TitleTemplate, variables),
            Body = RenderString(template.BodyTemplate, variables),
            Type = template.Type,
            Channels = template.Channels
        };
    }

    /// <inheritdoc/>
    public string RenderString(string template, Dictionary<string, string> variables)
    {
        if (string.IsNullOrEmpty(template))
            return template;

        // Create case-insensitive dictionary for variable lookup
        var caseInsensitiveVars = new Dictionary<string, string>(variables, StringComparer.OrdinalIgnoreCase);

        return VariablePattern().Replace(template, match =>
        {
            var variableName = match.Groups[1].Value;
            return caseInsensitiveVars.TryGetValue(variableName, out var value) ? value : match.Value;
        });
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<string>> GetAvailableTemplateKeysAsync()
    {
        return await _context.NotificationTemplates
            .Where(t => t.IsActive == true)
            .Select(t => t.TemplateKey)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<string>> ValidateVariablesAsync(string templateKey, Dictionary<string, string> variables)
    {
        var template = await _context.NotificationTemplates
            .FirstOrDefaultAsync(t => t.TemplateKey == templateKey);

        if (template == null)
            return new[] { "TEMPLATE_NOT_FOUND" };

        var missingVariables = new List<string>();
        var providedVarNames = new HashSet<string>(variables.Keys, StringComparer.OrdinalIgnoreCase);

        // Find all variables in title template
        foreach (Match match in VariablePattern().Matches(template.TitleTemplate))
        {
            var varName = match.Groups[1].Value;
            if (!providedVarNames.Contains(varName))
                missingVariables.Add(varName);
        }

        // Find all variables in body template
        foreach (Match match in VariablePattern().Matches(template.BodyTemplate))
        {
            var varName = match.Groups[1].Value;
            if (!providedVarNames.Contains(varName) && !missingVariables.Contains(varName))
                missingVariables.Add(varName);
        }

        return missingVariables;
    }
}
