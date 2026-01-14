using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ViecNhanh.Application.Interfaces.Services;

namespace ViecNhanh.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            // TODO: Integrate with SendGrid or SMTP
            _logger.LogInformation($"Email sent to {to}: {subject}");
            await Task.CompletedTask;
        }

        public async Task SendOtpEmailAsync(string to, string otpCode)
        {
            var subject = "ViecNhanh - Mã xác thực OTP";
            var body = $@"
                <h2>Mã xác thực của bạn</h2>
                <p>Mã OTP: <strong>{otpCode}</strong></p>
                <p>Mã này sẽ hết hạn sau 10 phút.</p>
            ";
            await SendEmailAsync(to, subject, body);
        }

        public async Task SendVerificationEmailAsync(string to, string verificationLink)
        {
            var subject = "ViecNhanh - Xác thực tài khoản";
            var body = $@"
                <h2>Xác thực tài khoản ViecNhanh</h2>
                <p>Vui lòng click vào link dưới để xác thực tài khoản:</p>
                <a href='{verificationLink}'>Xác thực tài khoản</a>
            ";
            await SendEmailAsync(to, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string to, string displayName)
        {
            var subject = "Chào mừng đến với ViecNhanh!";
            var body = $@"
                <h2>Xin chào {displayName},</h2>
                <p>Chào mừng bạn đến với ViecNhanh - nền tảng kết nối việc làm part-time nhanh chóng!</p>
            ";
            await SendEmailAsync(to, subject, body);
        }

        public async Task SendApplicationNotificationAsync(string to, string jobTitle, string employerName)
        {
            var subject = "ViecNhanh - Đơn ứng tuyển mới";
            var body = $@"
                <h2>Bạn có đơn ứng tuyển mới</h2>
                <p>Công việc: <strong>{jobTitle}</strong></p>
                <p>Từ: {employerName}</p>
            ";
            await SendEmailAsync(to, subject, body);
        }

        public async Task SendPasswordResetEmailAsync(string to, string resetLink)
        {
            var subject = "ViecNhanh - Đặt lại mật khẩu";
            var body = $@"
                <h2>Đặt lại mật khẩu</h2>
                <p>Click vào link dưới để đặt lại mật khẩu của bạn:</p>
                <a href='{resetLink}'>Đặt lại mật khẩu</a>
                <p>Link này sẽ hết hạn sau 1 giờ.</p>
            ";
            await SendEmailAsync(to, subject, body);
        }
    }
}
