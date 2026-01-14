using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<string> CreateVNPayPaymentUrlAsync(ulong orderId, decimal amount, string orderInfo);
        Task<bool> VerifyVNPayCallbackAsync(string queryString);
        Task<string> CreateMomoPaymentUrlAsync(ulong orderId, decimal amount, string orderInfo);
        Task<bool> VerifyMomoCallbackAsync(string payload);
    }
}
