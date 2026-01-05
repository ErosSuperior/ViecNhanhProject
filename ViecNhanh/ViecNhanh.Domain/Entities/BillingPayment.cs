using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Domain.Entities;

public class BillingPayment : BaseEntity
{
    public long OrderId { get; private set; }
    
    public PaymentProvider Provider { get; private set; }
    public string? ProviderTxnId { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    
    public Money Amount { get; private set; } = null!;
    public PaymentStatus Status { get; private set; } = PaymentStatus.INIT;
    
    public string? RawPayloadJson { get; private set; }
    public DateTime? PaidAt { get; private set; }

    // Navigation
    public BillingOrder Order { get; private set; } = null!;

    private BillingPayment() : base() { }

    public BillingPayment(long orderId, PaymentProvider provider, Money amount, string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("Idempotency key is required", nameof(idempotencyKey));

        OrderId = orderId;
        Provider = provider;
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        IdempotencyKey = idempotencyKey;
    }

    public void MarkSucceeded(string providerTxnId, string? rawPayloadJson = null)
    {
        Status = PaymentStatus.SUCCEEDED;
        ProviderTxnId = providerTxnId;
        RawPayloadJson = rawPayloadJson;
        PaidAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkFailed(string? rawPayloadJson = null)
    {
        Status = PaymentStatus.FAILED;
        RawPayloadJson = rawPayloadJson;
        UpdatedAt = DateTime.UtcNow;
    }
}

