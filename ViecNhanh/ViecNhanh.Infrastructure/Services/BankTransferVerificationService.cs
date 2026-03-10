using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Services
{
    /// <summary>
    /// Background service that continuously polls Sepay API to verify bank transfer payments.
    /// When a matching transaction is found (by order code in transaction content), 
    /// the order is automatically confirmed and subscription is activated.
    /// </summary>
    public class BankTransferVerificationService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BankTransferVerificationService> _logger;
        private readonly TimeSpan _pollingInterval = TimeSpan.FromSeconds(30); // Poll every 30 seconds

        public BankTransferVerificationService(
            IServiceProvider serviceProvider,
            ILogger<BankTransferVerificationService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[BANK_TRANSFER_VERIFY] Service started. Polling interval: {Interval} seconds", _pollingInterval.TotalSeconds);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckPendingBankTransfersAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[BANK_TRANSFER_VERIFY] Error occurred while checking bank transfers");
                }

                await Task.Delay(_pollingInterval, stoppingToken);
             }

            _logger.LogInformation("[BANK_TRANSFER_VERIFY] Service stopped");
        }

        private async Task CheckPendingBankTransfersAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var sepayService = scope.ServiceProvider.GetRequiredService<ISepayService>();

            // Get all pending bank transfer orders (created within last 24 hours)
            var cutoffTime = DateTime.UtcNow.AddHours(-24);
            var pendingOrders = await context.BillingOrders
                .Include(o => o.Plan)
                .Where(o => o.Status == "PENDING" && o.CreatedAt >= cutoffTime)
                .ToListAsync(stoppingToken);

            if (!pendingOrders.Any())
            {
                _logger.LogDebug("[BANK_TRANSFER_VERIFY] No pending orders found");
                return;
            }

            _logger.LogInformation("[BANK_TRANSFER_VERIFY] Found {Count} pending orders to check", pendingOrders.Count);

            // Fetch transactions from Sepay API
            var transactionResponse = await sepayService.GetTransactionsAsync();

            if (transactionResponse == null || !transactionResponse.Messages?.Success == true)
            {
                _logger.LogWarning("[BANK_TRANSFER_VERIFY] Failed to fetch transactions from Sepay API");
                return;
            }

            if (!transactionResponse.Transactions.Any())
            {
                _logger.LogDebug("[BANK_TRANSFER_VERIFY] No transactions returned from Sepay API");
                return;
            }

            _logger.LogDebug("[BANK_TRANSFER_VERIFY] Fetched {Count} transactions from Sepay", transactionResponse.Transactions.Count);

            // Check each pending order against transactions
            foreach (var order in pendingOrders)
            {
                if (stoppingToken.IsCancellationRequested)
                    break;

                // Find matching transaction by checking if transaction_content contains the order code
                var matchingTransaction = transactionResponse.Transactions
                    .FirstOrDefault(t => 
                        !string.IsNullOrEmpty(t.TransactionContent) && 
                        t.TransactionContent.Contains(order.OrderCode, StringComparison.OrdinalIgnoreCase) &&
                        t.AmountInDecimal >= order.FinalAmountVnd); // Also verify amount matches or exceeds

                if (matchingTransaction != null)
                {
                    _logger.LogInformation(
                        "[BANK_TRANSFER_VERIFY] Found matching transaction for order {OrderCode}. " +
                        "Transaction ID: {TxnId}, Amount: {Amount}, Content: {Content}",
                        order.OrderCode, 
                        matchingTransaction.Id, 
                        matchingTransaction.AmountIn, 
                        matchingTransaction.TransactionContent);

                    await ProcessSuccessfulPaymentAsync(context, order, matchingTransaction, stoppingToken);
                }
            }
        }

        private async Task ProcessSuccessfulPaymentAsync(
            AppDbContext context, 
            BillingOrder order, 
            SepayTransaction transaction,
            CancellationToken stoppingToken)
        {
            try
            {
                var now = DateTime.UtcNow;

                // Create BillingPayment record
                var billingPayment = new BillingPayment
                {
                    OrderId = order.Id,
                    Provider = "BANK",  // Changed from "BANK_TRANSFER" to match DB constraint
                    ProviderTxnId = transaction.Id,
                    IdempotencyKey = $"SEPAY_{transaction.Id}_{transaction.ReferenceNumber}",
                    AmountVnd = transaction.AmountInDecimal,
                    Status = "SUCCEEDED",
                    PaidAt = now,
                    RawPayloadJson = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        TransactionId = transaction.Id,
                        BankBrandName = transaction.BankBrandName,
                        AccountNumber = transaction.AccountNumber,
                        TransactionDate = transaction.TransactionDate,
                        AmountIn = transaction.AmountIn,
                        TransactionContent = transaction.TransactionContent,
                        ReferenceNumber = transaction.ReferenceNumber
                    }),
                    CreatedAt = now,
                    UpdatedAt = now
                };

                // Check if payment already exists (idempotency check)
                var existingPayment = await context.BillingPayments
                    .AnyAsync(p => p.IdempotencyKey == billingPayment.IdempotencyKey, stoppingToken);

                if (existingPayment)
                {
                    _logger.LogWarning("[BANK_TRANSFER_VERIFY] Payment already processed for transaction {TxnId}", transaction.Id);
                    return;
                }

                context.BillingPayments.Add(billingPayment);

                // Calculate subscription period based on plan
                var plan = order.Plan;
                var startAt = now;
                var endAt = plan.BillingPeriod.ToUpperInvariant() switch
                {
                    "DAY" => startAt.AddDays(plan.PeriodCount),
                    "WEEK" => startAt.AddDays(plan.PeriodCount * 7),
                    "MONTH" => startAt.AddMonths((int)plan.PeriodCount),
                    "YEAR" => startAt.AddYears((int)plan.PeriodCount),
                    _ => startAt.AddMonths((int)plan.PeriodCount)
                };

                // Cancel user's current active subscription if exists
                var userId = order.UserId;
                var currentSubscription = await context.Subscriptions
                    .Where(s => s.UserId == userId && s.Status == "ACTIVE")
                    .FirstOrDefaultAsync(stoppingToken);

                if (currentSubscription != null)
                {
                    currentSubscription.Status = "EXPIRED";  // Changed from "CANCELLED" to match DB constraint
                    currentSubscription.CancelledAt = now;
                    currentSubscription.UpdatedAt = now;

                    // Delete old subscription usages
                    var oldUsages = await context.SubscriptionUsages
                        .Where(su => su.SubscriptionId == currentSubscription.Id)
                        .ToListAsync(stoppingToken);

                    context.SubscriptionUsages.RemoveRange(oldUsages);
                }

                // Create new Subscription
                var newSubscription = new Subscription
                {
                    UserId = userId,
                    PlanId = plan.Id,
                    Status = "ACTIVE",
                    StartAt = startAt,
                    EndAt = endAt,
                    AutoRenew = false,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                context.Subscriptions.Add(newSubscription);
                await context.SaveChangesAsync(stoppingToken);

                // Update BillingOrder with subscription link and status
                order.SubscriptionId = newSubscription.Id;
                order.Status = "PAID";
                order.UpdatedAt = now;

                // Initialize subscription usages
                var periodStart = DateOnly.FromDateTime(new DateTime(now.Year, now.Month, 1));
                var periodEnd = periodStart.AddMonths(1).AddDays(-1);

                var planFeatures = await context.PlanFeatures
                    .Where(pf => pf.PlanId == plan.Id && pf.ValueType != null)
                    .ToListAsync(stoppingToken);

                var usageKeys = new[] { "POST_JOBS_PER_MONTH", "FLASH_JOBS_PER_MONTH", "FEATURED_BADGE", "APPLICATIONS", "MAX_ACTIVE_JOBS", "BOOST_COUNT_PER_MONTH" };

                foreach (var key in usageKeys)
                {
                    var feature = planFeatures.FirstOrDefault(pf => pf.FeatureKey == key);
                    if (feature != null)
                    {
                        var usage = new SubscriptionUsage
                        {
                            SubscriptionId = newSubscription.Id,
                            PeriodStart = periodStart,
                            PeriodEnd = periodEnd,
                            UsageKey = key,
                            UsedCount = 0,
                            CreatedAt = now,
                            UpdatedAt = now
                        };
                        context.SubscriptionUsages.Add(usage);
                    }
                }

                await context.SaveChangesAsync(stoppingToken);

                _logger.LogInformation(
                    "[BANK_TRANSFER_VERIFY] Successfully processed payment for order {OrderCode}. " +
                    "Subscription ID: {SubscriptionId}, Plan: {PlanName}, Valid until: {EndAt}",
                    order.OrderCode, newSubscription.Id, plan.Name, endAt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[BANK_TRANSFER_VERIFY] Error processing payment for order {OrderCode}", order.OrderCode);
            }
        }
    }
}
