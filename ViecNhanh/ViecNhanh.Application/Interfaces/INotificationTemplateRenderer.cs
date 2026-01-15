using ViecNhanh.Application.Common.Models;

namespace ViecNhanh.Application.Interfaces;

/// <summary>
/// Service for rendering notification templates with dynamic variables
/// </summary>
public interface INotificationTemplateRenderer
{
    /// <summary>
    /// Renders a notification template by replacing {{variable}} placeholders with actual values
    /// </summary>
    /// <param name="templateKey">The unique key of the template (e.g., "APPLICATION_ACCEPTED")</param>
    /// <param name="variables">Dictionary of variable names and their values</param>
    /// <returns>Rendered notification with title and body</returns>
    Task<RenderedNotification?> RenderAsync(string templateKey, Dictionary<string, string> variables);

    /// <summary>
    /// Renders a template string with variables
    /// </summary>
    /// <param name="template">The template string containing {{variable}} placeholders</param>
    /// <param name="variables">Dictionary of variable names and their values</param>
    /// <returns>The rendered string with placeholders replaced</returns>
    string RenderString(string template, Dictionary<string, string> variables);

    /// <summary>
    /// Gets all available template keys
    /// </summary>
    Task<IEnumerable<string>> GetAvailableTemplateKeysAsync();

    /// <summary>
    /// Validates that all required variables are provided for a template
    /// </summary>
    /// <param name="templateKey">The template key to validate</param>
    /// <param name="variables">The variables to check</param>
    /// <returns>List of missing variable names, empty if all provided</returns>
    Task<IEnumerable<string>> ValidateVariablesAsync(string templateKey, Dictionary<string, string> variables);
}
