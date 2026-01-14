using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("billing_payments")]
[Index("OrderId", "Status", Name = "idx_pay_order")]
[Index("IdempotencyKey", Name = "uq_payment_idempotency", IsUnique = true)]
[Index("Provider", "ProviderTxnId", Name = "uq_provider_txn", IsUnique = true)]
public partial class BillingPayment
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("order_id")]
    public ulong OrderId { get; set; }

    [Column("provider")]
    [StringLength(20)]
    public string Provider { get; set; } = null!;

    [Column("provider_txn_id")]
    [StringLength(100)]
    public string? ProviderTxnId { get; set; }

    [Column("idempotency_key")]
    [StringLength(80)]
    public string IdempotencyKey { get; set; } = null!;

    [Column("amount_vnd")]
    [Precision(12, 2)]
    public decimal AmountVnd { get; set; }

    [Column("status")]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    [Column("raw_payload_json", TypeName = "json")]
    public string? RawPayloadJson { get; set; }

    [Column("paid_at", TypeName = "datetime")]
    public DateTime? PaidAt { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("BillingPayments")]
    public virtual BillingOrder Order { get; set; } = null!;
}
