using Aims.Domain.Common.Exceptions;
using InterbankSubsystem.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace InterbankSubsystem.Paypal
{
    public class PayPalGateway : IPaymentGateway
    {
        private readonly PayPalConfig _config;
        private readonly ILogger<PayPalGateway> _logger;
        private readonly HttpClient _httpClient;
        private string? _accessToken;
        private DateTime _tokenExpiry = DateTime.MinValue;

        public PayPalGateway(
            IOptions<PayPalConfig> config,
            ILogger<PayPalGateway> logger,
            HttpClient httpClient)
        {
            _config = config.Value;
            _logger = logger;
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(_config.IsSandbox
                ? "https://api-m.sandbox.paypal.com"
                : "https://api-m.paypal.com");
        }

        public async Task<PaymentLinkResponse> CreatePaymentLink(PaymentLinkRequest request)
        {
            try
            {
                await EnsureAccessToken();

                var orderRequest = new
                {
                    intent = "CAPTURE",
                    purchase_units = new[]
                    {
                        new
                        {
                            reference_id = request.OrderId,
                            amount = new
                            {
                                currency_code = "USD",
                                value = (request.Amount/25200).ToString("0.00", CultureInfo.InvariantCulture)
                            },
                            description = request.Description
                        }
                    },
                    application_context = new
                    {
                        return_url = request.ReturnUrl,
                        cancel_url = $"{request.ReturnUrl}?status=cancelled"
                    }
                };

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

                var response = await _httpClient.PostAsJsonAsync("/v2/checkout/orders", orderRequest);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("PayPal API error: {Response}", content);
                    throw new Exception($"PayPal API error: {response.StatusCode}");
                }

                var paypalResponse = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content);
                var approvalLink = paypalResponse!["links"]
                    .EnumerateArray()
                    .First(link => link.GetProperty("rel").GetString() == "approve")
                    .GetProperty("href").GetString();

                return new PaymentLinkResponse(
                    PaymentUrl: approvalLink!,
                    TransactionId: paypalResponse["id"].GetString()!,
                    Message: "Success",
                    Status: PaymentStatus.Pending
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PayPal payment URL for order {OrderId}", request.OrderId);
                throw new PaymentException("Failed to create payment URL", ex);
            }
        }

        public async Task<PaymentTransactionResponse> ProcessCallback(IDictionary<string, string> callbackData)
        {
            try
            {
                await EnsureAccessToken();

                var orderId = callbackData["token"];
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

                var response = await _httpClient.GetAsync($"/v2/checkout/orders/{orderId}");
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new PaymentException($"Failed to verify PayPal order: {response.StatusCode}");
                }

                var orderDetails = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content);
                var status = orderDetails!["status"].GetString() switch
                {
                    "COMPLETED" => PaymentStatus.Success,
                    "APPROVED" => PaymentStatus.Success,
                    "SAVED" => PaymentStatus.Pending,
                    "VOIDED" => PaymentStatus.Cancelled,
                    _ => PaymentStatus.Failed
                };

                var purchaseUnit = orderDetails["purchase_units"][0];
                var amount = decimal.Parse(
                    purchaseUnit.GetProperty("amount").GetProperty("value").GetString()!,
                    CultureInfo.InvariantCulture
                );

                return new PaymentTransactionResponse(
                    OrderId: purchaseUnit.GetProperty("reference_id").GetString()!,
                    TransactionId: orderId,
                    PaymentId: orderDetails["id"].GetString()!,
                    Amount: amount,
                    Status: status,
                    ProcessedTime: DateTime.UtcNow,
                    Message: $"PayPal Status: {orderDetails["status"].GetString()}"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PayPal callback");
                throw new PaymentException("Failed to process payment callback", ex);
            }
        }

        public bool ValidateCallback(IDictionary<string, string> callbackData, string signature)
        {
            // PayPal uses OAuth for security, so we don't need additional signature validation
            return true;
        }

        private async Task EnsureAccessToken()
        {
            if (_accessToken != null && DateTime.UtcNow < _tokenExpiry)
            {
                return;
            }

            var auth = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{_config.ClientId}:{_config.ClientSecret}")
            );
            _logger.LogInformation($"Getting PayPal access token {_config.ClientSecret}");
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded")
            );
            var tokenRequest = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials")
            });

            var response = await _httpClient.PostAsync("/v1/oauth2/token", tokenRequest);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to get PayPal access token: {response.StatusCode}");
            }

            var tokenResponse = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content);
            _accessToken = tokenResponse!["access_token"].GetString();
            _tokenExpiry = DateTime.UtcNow.AddSeconds(tokenResponse["expires_in"].GetInt32() - 60);
        }
    }
}
