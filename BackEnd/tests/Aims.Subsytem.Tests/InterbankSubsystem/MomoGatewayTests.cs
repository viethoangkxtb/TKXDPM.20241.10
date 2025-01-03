using InterbankSubsystem.Interfaces;
using InterbankSubsystem.Momo;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Aims.Subsytem.Tests.InterbankSubsystem
{
    public class MomoGatewayTests
    {
        private readonly Mock<ILogger<MomoGateway>> _logger;
        private readonly Mock<HttpClient> _httpClient;
        private readonly MomoGateway _gateway;

        public MomoGatewayTests()
        {
            _logger = new Mock<ILogger<MomoGateway>>();
            _httpClient = new Mock<HttpClient>();
            var config = new MomoConfig
            {
                PartnerCode = "MOMOBKUN20180529",
                AccessKey = "klm05TvNBzhg7h7j",
                SecretKey = "at67qH6mk8w5Y1nAyMoYKMWACiEi2bsa",
                PaymentEndpoint = "https://test-payment.momo.vn/v2/gateway/api/create",
                IpnUrl = "http://localhost/ipn"
            };
            var options = new Mock<IOptions<MomoConfig>>();
            options.Setup(x => x.Value).Returns(config);

            var httpClientFactory = new Mock<IHttpClientFactory>();
            httpClientFactory.Setup(x => x.CreateClient(It.IsAny<string>()))
                .Returns(new HttpClient());

            _gateway = new MomoGateway(options.Object, _logger.Object, new HttpClient());
        }

        [Fact]
        public async Task CreatePaymentLink_ValidRequest_ReturnsLink()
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
            Assert.Equal(PaymentStatus.Pending, result.Status);
        }

        //[Fact]
        //public async Task ProcessCallback_ValidSignature_ReturnsSuccess()
        //{
        //    // Arrange
        //    var callbackData = new Dictionary<string, string>
        //{
        //    {"partnerCode", "TEST123"},
        //    {"orderId", "TEST001_20240101"},
        //    {"requestId", "REQ001"},
        //    {"amount", "100000"},
        //    {"orderInfo", "Test payment"},
        //    {"orderType", "momo_wallet"},
        //    {"transId", "2345678"},
        //    {"resultCode", "0"},
        //    {"message", "Success"},
        //    {"payType", "qr"},
        //    {"responseTime", "1704067200000"},
        //    {"extraData", ""},
        //    {"signature", "VALIDHASH"}
        //};

        //    // Act
        //    var result = await _gateway.ProcessCallback(callbackData);

        //    // Assert
        //    Assert.Equal(PaymentStatus.Success, result.Status);
        //    Assert.Equal("TEST001", result.OrderId);
        //}
    }
}
