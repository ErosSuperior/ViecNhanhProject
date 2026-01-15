using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentController> _logger;

    public PaymentController(
        AppDbContext context,
        IPaymentService paymentService,
        ILogger<PaymentController> logger)
    {
        _context = context;
        _paymentService = paymentService;
        _logger = logger;
    }

    /// <summary>
    /// VNPay IPN (Instant Payment Notification) callback
    /// </summary>
    [HttpGet("vnpay/callback")]
    public async Task<IActionResult> VNPayCallback()
    {
        try
        {
            var queryString = Request.QueryString.Value ?? "";
            _logger.LogInformation($"VNPay callback received: {queryString}");

            // Verify callback signature
            var isValid = await _paymentService.VerifyVNPayCallbackAsync(queryString);
            
            if (!isValid)
            {
                _logger.LogWarning("VNPay callback verification failed");
                return BadRequest(new { RspCode = "97", Message = "Invalid signature" });
            }

            // Parse VNPay response (mock implementation)
            var vnp_TxnRef = Request.Query["vnp_TxnRef"].ToString(); // Order ID
            var vnp_ResponseCode = Request.Query["vnp_ResponseCode"].ToString();
            var vnp_Amount = Request.Query["vnp_Amount"].ToString();

            if (vnp_ResponseCode == "00") // Success
            {
                // Update order status in database
                if (ulong.TryParse(vnp_TxnRef, out var orderId))
                {
                    var order = await _context.BillingOrders.FindAsync(orderId);
                    if (order != null)
                    {
                        order.Status = "PAID";
                        order.UpdatedAt = DateTime.UtcNow;
                        await _context.SaveChangesAsync();

                        _logger.LogInformation($"Order {orderId} marked as PAID via VNPay");
                        
                        return Ok(new { RspCode = "00", Message = "Confirm Success" });
                    }
                }
            }

            return Ok(new { RspCode = "00", Message = "Received" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing VNPay callback");
            return StatusCode(500, new { RspCode = "99", Message = "System error" });
        }
    }

    /// <summary>
    /// Momo IPN (Instant Payment Notification) callback
    /// </summary>
    [HttpPost("momo/callback")]
    public async Task<IActionResult> MomoCallback([FromBody] MomoCallbackRequest request)
    {
        try
        {
            _logger.LogInformation($"Momo callback received for order: {request.orderId}");

            // Verify callback signature
            var isValid = await _paymentService.VerifyMomoCallbackAsync(Request.Body.ToString() ?? "");
            
            if (!isValid)
            {
                _logger.LogWarning("Momo callback verification failed");
                return BadRequest(new { resultCode = 97, message = "Invalid signature" });
            }

            if (request.resultCode == 0) // Success
            {
                // Update order status
                if (ulong.TryParse(request.orderId, out var orderId))
                {
                    var order = await _context.BillingOrders.FindAsync(orderId);
                    if (order != null)
                    {
                        order.Status = "PAID";
                        order.UpdatedAt = DateTime.UtcNow;
                        await _context.SaveChangesAsync();

                        _logger.LogInformation($"Order {orderId} marked as PAID via Momo");
                    }
                }
            }

            return Ok(new { resultCode = 0, message = "Success" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Momo callback");
            return StatusCode(500, new { resultCode = 99, message = "System error" });
        }
    }

    /// <summary>
    /// ZaloPay IPN callback
    /// </summary>
    [HttpPost("zalopay/callback")]
    public async Task<IActionResult> ZaloPayCallback([FromBody] ZaloPayCallbackRequest request)
    {
        try
        {
            _logger.LogInformation($"ZaloPay callback received for app_trans_id: {request.app_trans_id}");

            // TODO: Verify ZaloPay signature

            if (request.return_code == 1) // Success
            {
                // Extract order ID from app_trans_id
                var parts = request.app_trans_id?.Split('_');
                if (parts?.Length >= 2 && ulong.TryParse(parts[1], out var orderId))
                {
                    var order = await _context.BillingOrders.FindAsync(orderId);
                    if (order != null)
                    {
                        order.Status = "PAID";
                        order.UpdatedAt = DateTime.UtcNow;
                        await _context.SaveChangesAsync();

                        _logger.LogInformation($"Order {orderId} marked as PAID via ZaloPay");
                    }
                }
            }

            return Ok(new { return_code = 1, return_message = "success" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing ZaloPay callback");
            return Ok(new { return_code = 0, return_message = "Failed" });
        }
    }
}

public class MomoCallbackRequest
{
    public string? partnerCode { get; set; }
    public string? orderId { get; set; }
    public string? requestId { get; set; }
    public long amount { get; set; }
    public string? orderInfo { get; set; }
    public string? orderType { get; set; }
    public long transId { get; set; }
    public int resultCode { get; set; }
    public string? message { get; set; }
    public string? payType { get; set; }
    public long responseTime { get; set; }
    public string? extraData { get; set; }
    public string? signature { get; set; }
}

public class ZaloPayCallbackRequest
{
    public string? app_id { get; set; }
    public string? app_trans_id { get; set; }
    public long app_time { get; set; }
    public string? app_user { get; set; }
    public long amount { get; set; }
    public string? embed_data { get; set; }
    public string? item { get; set; }
    public long zp_trans_id { get; set; }
    public long server_time { get; set; }
    public int channel { get; set; }
    public string? merchant_user_id { get; set; }
    public long user_fee_amount { get; set; }
    public long discount_amount { get; set; }
    public int return_code { get; set; }
    public string? return_message { get; set; }
    public string? sub_return_code { get; set; }
    public string? sub_return_message { get; set; }
    public string? mac { get; set; }
}
