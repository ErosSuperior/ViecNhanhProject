using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Services
{
    public interface ISmsService
    {
        Task SendSmsAsync(string phoneNumber, string message);
        Task SendOtpSmsAsync(string phoneNumber, string otpCode);
        Task SendVerificationSmsAsync(string phoneNumber, string code);
    }
}
