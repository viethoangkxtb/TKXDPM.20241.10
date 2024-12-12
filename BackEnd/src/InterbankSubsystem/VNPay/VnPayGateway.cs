using Aims.Domain.Common.Exceptions;
using InterbankSubsystem.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace InterbankSubsystem.VNPay
{
    public class VnPayGateway : IPaymentGateway
    {
        private readonly VnPayConfig _config;
        private readonly ILogger<VnPayGateway> _logger;

        public VnPayGateway(IOptions<VnPayConfig> config, ILogger<VnPayGateway> logger)
        {
            _config = config.Value;
            _logger = logger;
        }

        public async Task<PaymentLinkResponse> CreatePaymentLink(PaymentLinkRequest request)
        {
            try
            {
                var vnpayParams = new SortedList<string, string>();

                vnpayParams.Add("vnp_Version", "2.1.0");
                vnpayParams.Add("vnp_Command", "pay");
                vnpayParams.Add("vnp_TmnCode", _config.TmnCode);
                vnpayParams.Add("vnp_Amount", (request.Amount * 100).ToString("0")); // Không có thập phân
                vnpayParams.Add("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
                vnpayParams.Add("vnp_CurrCode", "VND");
                vnpayParams.Add("vnp_IpAddr", request.IpAddress);
                vnpayParams.Add("vnp_Locale", "vn");
                vnpayParams.Add("vnp_OrderInfo", $"Payment for order {request.OrderId}");
                vnpayParams.Add("vnp_OrderType", "other");
                vnpayParams.Add("vnp_ReturnUrl", request.ReturnUrl);
                vnpayParams.Add("vnp_TxnRef", $"{request.OrderId}_{DateTime.Now:yyyyMMddHHmmss}");

                var signData = string.Join("&", vnpayParams
                    .Where(kv => !string.IsNullOrEmpty(kv.Value))
                    .Select(kv => $"{kv.Key}={WebUtility.UrlEncode(kv.Value)}"));

                var hash = ComputeHmacSha512(_config.HashSecret, signData);
                vnpayParams.Add("vnp_SecureHash", hash);

                var queryString = string.Join("&", vnpayParams
                    .Select(kv => $"{kv.Key}={WebUtility.UrlEncode(kv.Value)}"));

                var paymentUrl = $"{_config.PaymentUrl}?{queryString}";

                return new PaymentLinkResponse(
                    PaymentUrl: paymentUrl,
                    TransactionId: request.OrderId,
                    Message: "Success",
                    Status: PaymentStatus.Pending
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating VNPay payment URL for order {OrderId}", request.OrderId);
                throw new PaymentException("Failed to create payment URL", ex);
            }
        }
        private string ComputeHmacSha512(string key, string data)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var dataBytes = Encoding.UTF8.GetBytes(data);

            using (var hmac = new HMACSHA512(keyBytes))
            {
                var hash = hmac.ComputeHash(dataBytes);
                return BitConverter.ToString(hash).Replace("-", "").ToUpper();
            }
        }

        public async Task<PaymentTransactionResponse> ProcessCallback(IDictionary<string, string> callbackData)
        {
            if (!ValidateCallback(callbackData, callbackData["vnp_SecureHash"]))
            {
                throw new PaymentException("Invalid callback signature");
            }

            var responseCode = callbackData["vnp_ResponseCode"];
            var transactionStatus = callbackData["vnp_TransactionStatus"];

            var status = (responseCode, transactionStatus) switch
            {
                ("00", "00") => PaymentStatus.Success,      // Giao dịch thành công
                ("24", _) => PaymentStatus.Cancelled,       // Giao dịch bị hủy
                ("15", _) => PaymentStatus.Cancelled,       // Giao dịch bị từ chối bởi ngân hàng
                ("09", _) => PaymentStatus.Failed,          // Giao dịch không thành công
                _ => PaymentStatus.Failed                   // Các trường hợp khác
            };

            var message = GetResponseMessage(responseCode);
            var txnRef = callbackData["vnp_TxnRef"];
            return new PaymentTransactionResponse(
                OrderId: txnRef.Split('_')[0],
                TransactionId: callbackData["vnp_TransactionNo"],
                PaymentId: callbackData["vnp_BankTranNo"],
                Amount: decimal.Parse(callbackData["vnp_Amount"]) / 100,
                Status: status,
                ProcessedTime: DateTime.ParseExact(callbackData["vnp_PayDate"], "yyyyMMddHHmmss", null),
                Message: message
            );
        }

        public bool ValidateCallback(IDictionary<string, string> callbackData, string secureHash)
        {
            var sortedParams = new SortedList<string, string>();
            foreach (var param in callbackData.Where(p => p.Key.StartsWith("vnp_") && p.Key != "vnp_SecureHash"))
            {
                sortedParams.Add(param.Key, param.Value);
            }

            var queryString = CreateQueryString(sortedParams);
            var calculatedHash = GenerateHash(queryString);

            return calculatedHash.Equals(secureHash, StringComparison.OrdinalIgnoreCase);
        }

        private string CreateQueryString(SortedList<string, string> parameters)
        {
            return string.Join("&", parameters.Select(kvp =>
                $"{kvp.Key}={HttpUtility.UrlEncode(kvp.Value)}"));
        }

        private string GenerateHash(string data)
        {
            using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(_config.HashSecret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        private string GetResponseMessage(string responseCode) => responseCode switch
        {
            "00" => "Giao dịch thành công",
            "07" => "Trừ tiền thành công. Giao dịch bị nghi ngờ (liên quan tới lừa đảo, giao dịch bất thường).",
            "09" => "Giao dịch không thành công do: Thẻ/Tài khoản của khách hàng chưa đăng ký dịch vụ InternetBanking tại ngân hàng.",
            "10" => "Giao dịch không thành công do: Khách hàng xác thực thông tin thẻ/tài khoản không đúng quá 3 lần",
            "11" => "Giao dịch không thành công do: Đã hết hạn chờ thanh toán. Xin quý khách vui lòng thực hiện lại giao dịch.",
            "12" => "Giao dịch không thành công do: Thẻ/Tài khoản của khách hàng bị khóa.",
            "13" => "Giao dịch không thành công do Quý khách nhập sai mật khẩu xác thực giao dịch (OTP).",
            "24" => "Giao dịch không thành công do: Khách hàng hủy giao dịch",
            "51" => "Giao dịch không thành công do: Tài khoản của quý khách không đủ số dư để thực hiện giao dịch.",
            "65" => "Giao dịch không thành công do: Tài khoản của Quý khách đã vượt quá hạn mức giao dịch trong ngày.",
            "75" => "Ngân hàng thanh toán đang bảo trì.",
            "79" => "Giao dịch không thành công do: KH nhập sai mật khẩu thanh toán quá số lần quy định.",
            _ => "Giao dịch không thành công."
        };
    }

}
