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

namespace InterbankSubsystem.Momo
{
    public class MomoGateway : IPaymentGateway
    {
        private readonly MomoConfig _config;
        private readonly ILogger<MomoGateway> _logger;
        private readonly HttpClient _httpClient;

        public MomoGateway(
            IOptions<MomoConfig> config,
            ILogger<MomoGateway> logger,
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
                var requestId = DateTime.UtcNow.Ticks.ToString();
                var orderId = $"{request.OrderId}_{DateTime.Now:yyyyMMddHHmmss}";
                var rawAmount = ((long)request.Amount).ToString(); // MoMo expects amount as long/string without decimals

                var expireTime = DateTime.UtcNow.AddMinutes(1000).ToString("yyyyMMddHHmmss");
                // Build raw signature string
                var rawHash = $"accessKey={_config.AccessKey}" +
                            $"&amount={rawAmount}" +
                            $"&extraData=" +
                            $"&ipnUrl={_config.IpnUrl}" +
                            $"&orderId={orderId}" +
                            $"&orderInfo={request.Description}" +
                            $"&partnerCode={_config.PartnerCode}" +
                            $"&redirectUrl={request.ReturnUrl}" +
                            $"&requestId={requestId}" +
                            $"&requestType=captureWallet";


                var signature = ComputeHmacSha256(rawHash, _config.SecretKey);

                var requestBody = new
                {
                    partnerCode = _config.PartnerCode,
                    partnerName = "Aims Store",
                    storeId = "AimsStore01",
                    requestId = requestId,
                    amount = rawAmount,
                    orderId = orderId,
                    orderInfo = request.Description,
                    redirectUrl = request.ReturnUrl,
                    ipnUrl = _config.IpnUrl,
                    requestType = "captureWallet",
                    extraData = "",
                    lang = "vi",
                    signature = signature,
                    expireTime = expireTime

                };

                _logger.LogInformation("MoMo Request: {@RequestBody}", requestBody);

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_config.PaymentEndpoint, httpContent);
                var responseContent = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("MoMo Response: {Response}", responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("MoMo API error: {StatusCode}, Response: {Response}",
                        response.StatusCode, responseContent);
                    throw new Exception($"MoMo API error: {response.StatusCode}");
                }

                var momoResponse = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(responseContent);

                if (momoResponse == null || !momoResponse.ContainsKey("payUrl"))
                {
                    throw new Exception($"Invalid MoMo response format: {responseContent}");
                }

                if (momoResponse.ContainsKey("resultCode") &&
                    momoResponse["resultCode"].GetInt32() != 0)
                {
                    var message = momoResponse.ContainsKey("message")
                        ? momoResponse["message"].GetString()
                        : "Unknown error";
                    throw new Exception($"MoMo error: {message}");
                }

                return new PaymentLinkResponse(
                    PaymentUrl: momoResponse["payUrl"].GetString()!,
                    TransactionId: orderId,
                    Message: "Success",
                    Status: PaymentStatus.Pending
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating MoMo payment URL for order {OrderId}", request.OrderId);
                throw;
            }
        }

        public async Task<PaymentTransactionResponse> ProcessCallback(IDictionary<string, string> callbackData)
        {
            if (!ValidateCallback(callbackData, callbackData["signature"]))
            {
                throw new PaymentException("Invalid callback signature");
            }

            var resultCode = int.Parse(callbackData["resultCode"]);
            var status = resultCode switch
            {
                0 => PaymentStatus.Success,
                1006 => PaymentStatus.Cancelled,
                _ => PaymentStatus.Failed
            };

            var message = GetResponseMessage(resultCode);
            var orderId = callbackData["orderId"].Split('_')[0];
            var timestamp = long.Parse(callbackData["responseTime"]);
            var processedTime = DateTimeOffset.FromUnixTimeMilliseconds(timestamp).DateTime;
            return new PaymentTransactionResponse(
                OrderId: orderId,
                TransactionId: callbackData["transId"],
                PaymentId: callbackData["requestId"],
                Amount: decimal.Parse(callbackData["amount"]),
                Status: status,
                ProcessedTime: processedTime,
                Message: message
            );
        }

        public bool ValidateCallback(IDictionary<string, string> callbackData, string signature)
        {
            try
            {
                var rawHash = $"accessKey={_config.AccessKey}" +
                             $"&amount={callbackData["amount"]}" +
                             $"&extraData={callbackData["extraData"]}" +
                             $"&message={callbackData["message"]}" +
                             $"&orderId={callbackData["orderId"]}" +
                             $"&orderInfo={callbackData["orderInfo"]}" +
                             $"&orderType={callbackData["orderType"]}" +
                             $"&partnerCode={callbackData["partnerCode"]}" +
                             $"&payType={callbackData["payType"]}" +
                             $"&requestId={callbackData["requestId"]}" +
                             $"&responseTime={callbackData["responseTime"]}" +
                             $"&resultCode={callbackData["resultCode"]}" +
                             $"&transId={callbackData["transId"]}";

                var calculatedSignature = ComputeHmacSha256(rawHash, _config.SecretKey);
                return calculatedSignature.Equals(signature, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating MoMo callback signature");
                return false;
            }
        }

        private string ComputeHmacSha256(string message, string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            using var hmac = new HMACSHA256(keyBytes);
            var hashBytes = hmac.ComputeHash(messageBytes);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        private string GetResponseMessage(int resultCode) => resultCode switch
        {
            0 => "Giao dịch thành công",
            9000 => "Giao dịch không thành công do: Partner không hỗ trợ thanh toán đơn hàng có VAT",
            1006 => "Giao dịch bị từ chối bởi người dùng",
            1003 => "Giao dịch không hợp lệ",
            1004 => "Giao dịch bị từ chối bởi MoMo",
            1007 => "Giao dịch bị hủy bởi hệ thống",
            1005 => "Không đủ tiền trong ví",
            _ => "Giao dịch thất bại"
        };
    }
}
