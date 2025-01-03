using Moq;
using InterbankSubsystem.Interfaces;
using InterbankSubsystem.VNPay;
using InterbankSubsystem.Momo;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Aims.Subsytem.Tests.InterbankSubsystem
{
    public class VNPayGatewayTests
    {
        private readonly Mock<ILogger<VnPayGateway>> _logger;
        private readonly VnPayGateway _gateway;
        private readonly VnPayConfig _config;

        public VNPayGatewayTests()
        {
            _logger = new Mock<ILogger<VnPayGateway>>();
            _config = new VnPayConfig
            {
                TmnCode = "TEST123",
                HashSecret = "ABCDEF123456",
                PaymentUrl = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html"
            };
            var options = new Mock<IOptions<VnPayConfig>>();
            options.Setup(x => x.Value).Returns(_config);
            _gateway = new VnPayGateway(options.Object, _logger.Object);
        }

        [Fact]
        public async Task CreatePaymentLink_Success()
        {
            // Arrange
            var request = new PaymentLinkRequest(
                OrderId: "TEST001",
                Amount: 100000m,
                Description: "Test payment",
                ReturnUrl: "http://localhost/return",
                IpAddress: "127.0.0.1"
            );

            // Act
            var result = await _gateway.CreatePaymentLink(request);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.PaymentUrl);
            Assert.Contains(_config.TmnCode, result.PaymentUrl);
            Assert.Equal(PaymentStatus.Pending, result.Status);
        }

        //[Fact]
        //public async Task ProcessCallback_ValidSignature_ReturnsSuccess()
        //{
        //    // Arrange
        //    var callbackData = new Dictionary<string, string>
        //{
        //    {"vnp_ResponseCode", "00"},
        //    {"vnp_TransactionNo", "12345678"},
        //    {"vnp_TxnRef", "TEST001_20240101"},
        //    {"vnp_Amount", "10000000"},
        //    {"vnp_PayDate", "20240101120000"},
        //    {"vnp_BankTranNo", "VNP123456"},
        //    {"vnp_OrderInfo", "Test payment"},
        //    {"vnp_SecureHash", "VALIDHASH"}
        //};

        //    // Act
        //    var result = await _gateway.ProcessCallback(callbackData);

        //    // Assert
        //    Assert.Equal(PaymentStatus.Success, result.Status);
        //    Assert.Equal("TEST001", result.OrderId);
        //}
    }

}
