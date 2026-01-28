using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ViecNhanh.Application.Interfaces.Services;

namespace ViecNhanh.Infrastructure.Services
{
    public partial class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(IConfiguration configuration, ILogger<PaymentService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        private string GetVnPayHash(string rawData, string secret)
        {
            using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(secret));
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
        }

        public async Task<string> CreateVNPayPaymentUrlAsync(ulong orderId, decimal amountVnd, string orderInfo)
        {
            var cfg = _configuration.GetSection("VNPAY");
            var vnpUrl = cfg["Url"]!;
            var vnpTmnCode = cfg["TmnCode"]!;
            var vnpHashSecret = cfg["HashSecret"]!;
            var vnpReturnUrl = cfg["ReturnUrl"]!;

            // VNPay expects amount in *100 (no decimal) — convert decimal VND to integer (e.g. 10000 -> 1000000)
            var amountInt = (long)(amountVnd * 100m);

            var vnpParams = new Dictionary<string, string>
            {
                ["vnp_Version"] = "2.1.0",
                ["vnp_Command"] = "pay",
                ["vnp_TmnCode"] = vnpTmnCode,
                ["vnp_Amount"] = amountInt.ToString(),
                ["vnp_CurrCode"] = "VND",
                ["vnp_TxnRef"] = orderId.ToString(),
                ["vnp_OrderInfo"] = orderInfo,
                ["vnp_OrderType"] = "other",
                ["vnp_ReturnUrl"] = vnpReturnUrl,
                ["vnp_IpAddr"] = Dns.GetHostName(), // or client's IP passed from controller
                ["vnp_CreateDate"] = DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                // optionally set vnp_ExpireDate
            };

            // sort by key
            var ordered = vnpParams.OrderBy(k => k.Key, StringComparer.Ordinal);
            var query = string.Join("&", ordered.Select(kvp => WebUtility.UrlEncode(kvp.Key) + "=" + WebUtility.UrlEncode(kvp.Value)));
            // create secure hash data in VNPay expected format: key1=value1&key2=value2...
            var rawData = string.Join("&", ordered.Select(kvp => $"{kvp.Key}={kvp.Value}"));
            var secureHash = GetVnPayHash(rawData, vnpHashSecret);

            var paymentUrl = $"{vnpUrl}?{query}&vnp_SecureHash={secureHash}";
            await Task.CompletedTask;
            return paymentUrl;
        }

        public async Task<bool> VerifyVNPayCallbackAsync(IReadOnlyDictionary<string, string> queryParams)
        {
            var cfg = _configuration.GetSection("VNPAY");
            var vnpHashSecret = cfg["HashSecret"]!;

            // extract vnp_SecureHash and other params
            if (!queryParams.TryGetValue("vnp_SecureHash", out var receivedHash)) return false;

            // remove secure hash params and build raw data sorted by key
            var filtered = queryParams
                .Where(kvp => kvp.Key.StartsWith("vnp_") && kvp.Key != "vnp_SecureHash" && kvp.Key != "vnp_SecureHashType")
                .OrderBy(kvp => kvp.Key, StringComparer.Ordinal);

            var rawData = string.Join("&", filtered.Select(kvp => $"{kvp.Key}={kvp.Value}"));
            var computed = GetVnPayHash(rawData, vnpHashSecret);

            var ok = string.Equals(computed, receivedHash, StringComparison.OrdinalIgnoreCase);
            await Task.CompletedTask;
            return ok;
        }

        public async Task<bool> VerifyVNPayCallbackAsync(string queryString)
        {
            // TODO: Implement VNPay signature verification
            _logger.LogInformation("VNPay callback verified (mock)");
            await Task.CompletedTask;
            return true;
        }

        public async Task<string> CreateMomoPaymentUrlAsync(ulong orderId, decimal amount, string orderInfo)
        {
            // TODO: Integrate with Momo SDK
            _logger.LogInformation($"Momo payment URL created for order {orderId}: {amount} VND");
            var mockUrl = $"https://test-payment.momo.vn/gw_payment/transactionProcessor?orderId={orderId}&amount={amount}";
            await Task.CompletedTask;
            return mockUrl;
        }

        public async Task<bool> VerifyMomoCallbackAsync(string payload)
        {
            // TODO: Implement Momo signature verification
            _logger.LogInformation("Momo callback verified (mock)");
            await Task.CompletedTask;
            return true;
        }
    }
}
