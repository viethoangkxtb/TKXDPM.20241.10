using Aims.Domain.Common.Exceptions;
using InterbankSubsystem.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace InterbankSubsystem.PayOS
{
    public class PayOSGateway : IPaymentGateway
    {
        private readonly PayOSConfig _config;
        private readonly ILogger<PayOSGateway> _logger;
        private readonly HttpClient _httpClient;
        private static readonly Random _random = new Random();

        public PayOSGateway(
            IOptions<PayOSConfig> config,
            ILogger<PayOSGateway> logger,
            HttpClient httpClient)
        {
            _config = config.Value;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<PaymentLinkResponse> CreatePaymentLink(PaymentLinkRequest request)
        {
            try
            {
                // Generate a numeric orderCode that's within PayOS limits
                var uniqueNumber = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var randomPart = _random.Next(1000, 9999);
                var orderCode = $"{uniqueNumber}{randomPart}";

                // Ensure orderCode is within PayOS limits
                if (!long.TryParse(orderCode, out var numericOrderCode) ||
                    numericOrderCode > 9007199254740991) // PayOS max value
                {
                    orderCode = orderCode.Substring(orderCode.Length - 15); // Take last 15 digits
                }

                var amount = ((long)request.Amount).ToString();

                // Create a shortened description (max 25 chars) that includes the real order ID reference
                var shortDesc = $"Order #{request.OrderId.ToString().Substring(0, 8)}";

                // Sort parameters alphabetically and build query string
                var dataStr = $"amount={amount}" +
                            $"&cancelUrl={request.ReturnUrl}?status=cancelled" +
                            $"&description={shortDesc}" +
                            $"&orderCode={orderCode}" +
                            $"&returnUrl={request.ReturnUrl}";

                _logger.LogInformation("Raw signature string: {DataStr}", dataStr);

                // Generate HMAC SHA256 signature
                var signature = GenerateHmacSha256(dataStr, _config.ChecksumKey);
                _logger.LogInformation("Generated signature: {Signature}", signature);

                var requestBody = new
                {
                    orderCode = long.Parse(orderCode),
                    amount = long.Parse(amount),
                    description = shortDesc,
                    returnUrl = request.ReturnUrl,
                    cancelUrl = $"{request.ReturnUrl}?status=cancelled",
                    signature = signature,
                    guid = request.OrderId.ToString()
                };

                _logger.LogInformation("PayOS Request: {@RequestBody}", requestBody);

                // Set required headers
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("x-client-id", _config.ClientId);
                _httpClient.DefaultRequestHeaders.Add("x-api-key", _config.ApiKey);

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_config.PaymentUrl + "/v2/payment-requests", httpContent);
                var responseContent = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("PayOS Response: {Response}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("PayOS API error: {StatusCode}, Response: {Response}",
                        response.StatusCode, responseContent);
                    throw new Exception($"PayOS API error: {response.StatusCode}");
                }

                var payosResponse = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(responseContent);
                if (payosResponse == null)
                {
                    throw new Exception($"Invalid PayOS response format: {responseContent}");
                }

                // Check response code
                if (payosResponse.TryGetValue("code", out var codeElement) &&
                    codeElement.GetString() != "00")
                {
                    var desc = payosResponse.TryGetValue("desc", out var descElement)
                        ? descElement.GetString()
                        : "Unknown error";
                    throw new Exception($"PayOS error: {desc}");
                }

                // Get checkout URL from response data
                if (!payosResponse.ContainsKey("data") || payosResponse["data"].ValueKind == JsonValueKind.Null)
                {
                    throw new Exception($"Missing or null data in PayOS response: {responseContent}");
                }

                var data = payosResponse["data"];
                var checkoutUrl = data.GetProperty("checkoutUrl").GetString();
                if (string.IsNullOrEmpty(checkoutUrl))
                {
                    throw new Exception("Missing checkout URL in PayOS response");
                }

                // Store mapping between PayOS orderCode and our orderId
                await StoreOrderMapping(orderCode, request.OrderId.ToString());

                return new PaymentLinkResponse(
                    PaymentUrl: checkoutUrl,
                    TransactionId: request.OrderId.ToString(), // Use our orderId for consistency
                    Message: "Success",
                    Status: PaymentStatus.Pending
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PayOS payment URL for order {OrderId}", request.OrderId);
                throw;
            }
        }

        private async Task StoreOrderMapping(string payosOrderCode, string ourOrderId)
        {
            // TODO: Implement storage of PayOS orderCode to our orderId mapping
            // This could be in Redis, database, or other storage
            _logger.LogInformation("Storing order mapping - PayOS: {PayOSOrderCode}, Our: {OurOrderId}",
                payosOrderCode, ourOrderId);
        }

        public async Task<PaymentTransactionResponse> ProcessCallback(IDictionary<string, string> callbackData)
        {
            try
            {
                _logger.LogInformation("Processing PayOS callback: {@CallbackData}", callbackData);

                // Check status code
                var statusCode = callbackData["code"];
                var orderStatus = callbackData["status"];

                var status = (statusCode, orderStatus) switch
                {
                    ("00", "PAID") => PaymentStatus.Success,
                    (_, "CANCELLED") => PaymentStatus.Cancelled,
                    (_, "PENDING") => PaymentStatus.Pending,
                    _ => PaymentStatus.Failed
                };

                // Get PayOS order code
                var payosOrderCode = callbackData["orderCode"];
                Guid? transactionGuid = null;
                if (callbackData.TryGetValue("guid", out var guidString))
                {
                    if (Guid.TryParse(guidString, out var parsedGuid))
                    {
                        transactionGuid = parsedGuid;
                    }
                }
                // TODO: Get real order ID from mapping
                // var realOrderId = await GetOurOrderId(payosOrderCode);

                return new PaymentTransactionResponse(
                    OrderId: transactionGuid.ToString(), // For now use PayOS order code
                    TransactionId: callbackData["id"],
                    PaymentId: callbackData["id"],
                    Amount: 0, // Amount not included in callback
                    Status: status,
                    ProcessedTime: DateTime.UtcNow,
                    Message: $"PayOS payment {orderStatus}"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PayOS callback");
                throw;
            }
        }

        private async Task<string?> GetOurOrderId(string payosOrderCode)
        {
            // TODO: Implement retrieval of our orderId from stored mapping
            // This could be from Redis, database, or other storage
            _logger.LogInformation("Getting our orderId for PayOS orderCode: {PayOSOrderCode}", payosOrderCode);
            return null; // Return null if mapping not found
        }

        public bool ValidateCallback(IDictionary<string, string> callbackData)
        {
            try
            {
                // Sort parameters and create query string
                var sortedParams = new SortedDictionary<string, string>(callbackData);
                var signature = sortedParams["signature"];
                sortedParams.Remove("signature"); // Remove signature before creating query string

                var dataStr = string.Join("&", sortedParams.Select(p => $"{p.Key}={p.Value}"));
                _logger.LogInformation("Callback data string: {DataStr}", dataStr);

                var calculatedSignature = GenerateHmacSha256(dataStr, _config.ChecksumKey);
                _logger.LogInformation("Calculated signature: {CalculatedSignature}", calculatedSignature);
                _logger.LogInformation("Received signature: {ReceivedSignature}", signature);

                return calculatedSignature.Equals(signature, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating PayOS callback signature");
                return false;
            }
        }

        private string GenerateHmacSha256(string data, string key)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
        private static long EncodeGuidToLong(Guid guid)
        {
            return BitConverter.ToInt64(guid.ToByteArray(), 0);
        }

        private static Guid DecodeLongToGuid(long value)
        {
            var bytes = new byte[16];
            BitConverter.GetBytes(value).CopyTo(bytes, 0);
            return new Guid(bytes);
        }

        public bool ValidateCallback(IDictionary<string, string> callbackData, string secureHash)
        {
            throw new NotImplementedException();
        }
    }
}
