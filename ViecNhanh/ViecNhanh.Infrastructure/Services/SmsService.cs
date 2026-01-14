using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ViecNhanh.Application.Interfaces.Services;

namespace ViecNhanh.Infrastructure.Services
{
    public class SmsService : ISmsService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SmsService> _logger;

        public SmsService(IConfiguration configuration, ILogger<SmsService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendSmsAsync(string phoneNumber, string message)
        {
            // TODO: Integrate with Twilio or VNPT SMS Gateway
            _logger.LogInformation($"SMS sent to {phoneNumber}: {message}");
            await Task.CompletedTask;
        }

        public async Task SendOtpSmsAsync(string phoneNumber, string otpCode)
        {
            var message = $"ViecNhanh - Ma xac thuc OTP cua ban: {otpCode}. Ma nay se het han sau 10 phut.";
            await SendSmsAsync(phoneNumber, message);
        }

        public async Task SendVerificationSmsAsync(string phoneNumber, string code)
        {
            var message = $"ViecNhanh - Ma xac thuc: {code}";
            await SendSmsAsync(phoneNumber, message);
        }
    }
}
