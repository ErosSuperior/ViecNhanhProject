using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ViecNhanh.Infrastructure.Services
{
    public interface ISepayService
    {
        Task<SepayTransactionResponse?> GetTransactionsAsync();
    }

    public class SepayService : ISepayService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SepayService> _logger;

        public SepayService(HttpClient httpClient, IConfiguration configuration, ILogger<SepayService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<SepayTransactionResponse?> GetTransactionsAsync()
        {
            try
            {
                var sepayConfig = _configuration.GetSection("Sepay");
                var apiKey = sepayConfig["APIKey"];
                var transactionListUrl = sepayConfig["TransactionListUrl"];

                if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(transactionListUrl))
                {
                    _logger.LogWarning("[SEPAY] API Key or Transaction List URL is not configured");
                    return null;
                }

                // Set Bearer token
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                var response = await _httpClient.GetAsync(transactionListUrl);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("[SEPAY] API returned status code: {StatusCode}", response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("[SEPAY] API Response: {Content}", content);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = JsonSerializer.Deserialize<SepayTransactionResponse>(content, options);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SEPAY] Error fetching transactions from Sepay API");
                return null;
            }
        }
    }

    // Response models for Sepay API
    public class SepayTransactionResponse
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }

        [JsonPropertyName("messages")]
        public SepayMessages? Messages { get; set; }

        [JsonPropertyName("transactions")]
        public List<SepayTransaction> Transactions { get; set; } = new();
    }

    public class SepayMessages
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }
    }

    public class SepayTransaction
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("bank_brand_name")]
        public string BankBrandName { get; set; } = string.Empty;

        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; } = string.Empty;

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; } = string.Empty;

        [JsonPropertyName("amount_out")]
        public string AmountOut { get; set; } = string.Empty;

        [JsonPropertyName("amount_in")]
        public string AmountIn { get; set; } = string.Empty;

        [JsonPropertyName("accumulated")]
        public string Accumulated { get; set; } = string.Empty;

        [JsonPropertyName("transaction_content")]
        public string TransactionContent { get; set; } = string.Empty;

        [JsonPropertyName("reference_number")]
        public string ReferenceNumber { get; set; } = string.Empty;

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("sub_account")]
        public string? SubAccount { get; set; }

        [JsonPropertyName("bank_account_id")]
        public string BankAccountId { get; set; } = string.Empty;

        // Helper property to get amount_in as decimal
        public decimal AmountInDecimal => decimal.TryParse(AmountIn, out var amount) ? amount : 0;
    }
}
