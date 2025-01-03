using EmailSubsystem.Services;
using EmailSubsystem.Templates;
using EmailSubsystem;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using EmailSubsystem.Exceptions;

namespace Aims.Subsytem.Tests.MailSubsystem
{
    public class SmtpEmailServiceTests
    {
        private readonly Mock<ILogger<SmtpEmailService>> _logger;
        private readonly SmtpEmailService _service;
        private readonly EmailOptions _options;

        public SmtpEmailServiceTests()
        {
            _logger = new Mock<ILogger<SmtpEmailService>>();
            _options = new EmailOptions
            {
                Host = "smtp.test.com",
                Port = 587,
                Username = "k58a01.mmh@gmail.com",
                Password = "lidv mggk dant firn",
                EnableSsl = true,
                FromEmail = "k58a01.mmh@gmail.com",
                FromName = "Test System"
            };

            var options = new Mock<IOptions<EmailOptions>>();
            options.Setup(x => x.Value).Returns(_options);

            _service = new SmtpEmailService(options.Object, _logger.Object);
        }

        [Fact]
        public async Task SendTemplatedEmail_OrderConfirmation_Success()
        {
            // Arrange
            var orderData = new
            {
                CustomerName = "Test User",
                OrderId = "TEST001",
                OrderItems = "<tr><td>Test Product</td><td>1</td><td>100.00</td></tr>",
                SubTotal = "100.00",
                VAT = "10.00",
                ShippingFee = "20.00",
                Total = "130.00",
                OrderUrl = "http://test.com/orders/TEST001",
                CancellationUrl = "http://test.com/orders/TEST001/cancel"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<EmailException>(() =>
                _service.SendTemplatedEmailAsync(
                    "hoang.mm215381@sis.hust.edu.vn",
                    "OrderConfirmed",
                    orderData
                )
            );

            Assert.IsType<SmtpException>(ex.InnerException);
        }

        [Fact]
        public async Task SendTemplatedEmail_PaymentSuccess_Success()
        {
            // Arrange
            var paymentData = new
            {
                CustomerName = "Test User",
                OrderId = "TEST001",
                Amount = "130.00",
                OrderUrl = "http://test.com/orders/TEST001"
            };

            var pdfInvoice = new byte[] { 1, 2, 3, 4, 5 };
            var attachment = new EmailAttachment
            {
                FileName = "Invoice_TEST001.pdf",
                Content = pdfInvoice,
                ContentType = "application/pdf"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<EmailException>(() =>
                _service.SendTemplatedEmailAsync(
                    "hoang.mm215381@sis.hust.edu.vn",
                    "PaymentSuccess",
                    paymentData,
                    new List<EmailAttachment> { attachment }
                )
            );

            Assert.IsType<SmtpException>(ex.InnerException);
        }
    }

}