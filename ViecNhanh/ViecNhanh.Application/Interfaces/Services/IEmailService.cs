using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendOtpEmailAsync(string to, string otpCode);
        Task SendVerificationEmailAsync(string to, string verificationLink);
        Task SendWelcomeEmailAsync(string to, string displayName);
        Task SendApplicationNotificationAsync(string to, string jobTitle, string employerName);
        Task SendPasswordResetEmailAsync(string to, string resetLink);
    }
}
