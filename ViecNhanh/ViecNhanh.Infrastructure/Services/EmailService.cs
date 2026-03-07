using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ViecNhanh.Application.Interfaces.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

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
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettings");
                var smtpServer = emailSettings["SmtpServer"] ?? throw new InvalidOperationException("SMTP Server not configured");
                var smtpPort = int.Parse(emailSettings["SmtpPort"] ?? "587");
                var senderName = emailSettings["SenderName"] ?? "ViecNhanh";
                var senderEmail = emailSettings["SenderEmail"] ?? throw new InvalidOperationException("Sender Email not configured");
                var username = emailSettings["Username"] ?? throw new InvalidOperationException("Email Username not configured");
                var password = emailSettings["Password"] ?? throw new InvalidOperationException("Email Password not configured");

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(senderName, senderEmail));
                message.To.Add(new MailboxAddress("", to));
                message.Subject = subject;

                var builder = new BodyBuilder
                {
                    HtmlBody = body
                };
                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();
                
                // Connect to SMTP server
                await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
                
                // Authenticate
                await client.AuthenticateAsync(username, password);
                
                // Send email
                await client.SendAsync(message);
                
                // Disconnect
                await client.DisconnectAsync(true);

                _logger.LogInformation($"Email successfully sent to {to}: {subject}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {to}: {subject}");
                throw;
            }
        }

        public async Task SendOtpEmailAsync(string to, string otpCode)
        {
            var subject = "ViecNhanh - Mã xác thực OTP";
            var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 30px; border: 1px solid #ddd; border-top: none; }}
        .otp-code {{ font-size: 32px; font-weight: bold; color: #4CAF50; text-align: center; padding: 20px; background-color: #fff; border: 2px dashed #4CAF50; border-radius: 5px; margin: 20px 0; letter-spacing: 5px; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
        .warning {{ color: #f44336; font-weight: bold; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔐 Xác thực tài khoản ViecNhanh</h1>
        </div>
        <div class='content'>
            <p>Xin chào,</p>
            <p>Bạn đã yêu cầu mã xác thực OTP để hoàn tất đăng ký tài khoản tại <strong>ViecNhanh</strong>.</p>
            <p>Mã OTP của bạn là:</p>
            <div class='otp-code'>{otpCode}</div>
            <p><span class='warning'>⚠️ Lưu ý:</span> Mã này sẽ hết hạn sau <strong>10 phút</strong>.</p>
            <p>Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email này.</p>
        </div>
        <div class='footer'>
            <p>© 2026 ViecNhanh - Nền tảng kết nối việc làm part-time</p>
            <p>Email này được gửi tự động, vui lòng không trả lời.</p>
        </div>
    </div>
</body>
</html>";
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
