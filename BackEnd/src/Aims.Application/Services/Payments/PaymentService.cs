using Aims.Application.Data;
using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
using InterbankSubsystem.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Payments
{
    public class PaymentService : IPaymentService
    {
        private readonly IApplicationDbContext _context;
        private readonly IPaymentGateway _paymentGateway;
        private readonly ILogger<PaymentService> _logger;
        //private readonly Dictionary<string, IPaymentGateway> _paymentGateways;
        public PaymentService(
            IApplicationDbContext context,
            IPaymentGateway paymentGateway,
            ILogger<PaymentService> logger
            //Dictionary<string, IPaymentGateway> paymentGateways
            )
        {
            _context = context;
            _paymentGateway = paymentGateway;
            _logger = logger;
            //_paymentGateways = paymentGateways;
        }

        public async Task<string> CreatePaymentUrl(Guid orderId,  string ipAddress, string provider = "vnpay")
        {
            //if (!_paymentGateways.TryGetValue(provider, out var gateway))
            //    throw new PaymentException($"Payment provider {provider} not found");
            var order = await _context.Orders
                .Include(o => o.Invoice)
                .ThenInclude(i => i!.PaymentTransaction)
                .FirstOrDefaultAsync(o => o.Id == orderId)
                ?? throw new DomainException("Order not found");

            if (order.Invoice == null)
                throw new DomainException("Order invoice not found");

            if (order.Invoice.PaymentTransaction.Status == "Completed")
            {
                throw new PaymentException("Payment already completed");
            }
            var transaction = order.Invoice.PaymentTransaction;

            var request = new PaymentLinkRequest(
                OrderId: order.Id.ToString(),
                Amount: order.Invoice.Amount,
                Description: $"Payment for order {order.Id}",
                //ReturnUrl: "https://localhost:55555/api/v1/Payment/callback",
                ReturnUrl: "http://aims.maiminhhoang.id.vn/api/v1/Payment/callback",
                IpAddress: ipAddress
            );

            try
            {
                var response = await _paymentGateway.CreatePaymentLink(request);
                if (response.Status == PaymentStatus.Failed)
                {
                    transaction.UpdateStatus("Failed");
                    throw new PaymentException("Failed to create payment URL");
                }
                await _context.SaveChangesAsync(CancellationToken.None);
                _logger.LogInformation(
                    "Created payment URL for order {OrderId}. Transaction ID: {TransactionId}",
                    orderId,
                    transaction.Id
                );

                return response.PaymentUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment URL for order {OrderId}", orderId);
                throw new PaymentException("Failed to create payment URL", ex);
            }
        }

        public async Task<PaymentTransaction> ProcessPaymentCallback(IDictionary<string, string> callbackData)
        {
            try
            {
                var response = await _paymentGateway.ProcessCallback(callbackData);
                var orderId = Guid.Parse(response.OrderId);

                var order = await _context.Orders
                    .Include(o => o.Invoice)
                    .ThenInclude(i => i!.PaymentTransaction)
                    .FirstOrDefaultAsync(o => o.Id == orderId)
                    ?? throw new DomainException("Order not found");

                var transaction = order.Invoice!.PaymentTransaction
                   ?? throw new PaymentException("No pending transaction found");

                var (transactionStatus, orderStatus) = response.Status switch
                {
                    PaymentStatus.Success => ("Completed", "Paid"),
                    PaymentStatus.Cancelled => ("Cancelled", "PaymentCancelled"),
                    PaymentStatus.Failed => ("Failed", "PaymentFailed"),
                    _ => ("Failed", "PaymentFailed")
                };
                transaction.UpdateStatus(transactionStatus);

                order.UpdateStatus(orderStatus);

                _logger.LogInformation(
                    "Payment {Status} for order {OrderId}. Message: {Message}",
                    transactionStatus,
                    orderId,
                    response.Message
                );

                await _context.SaveChangesAsync(CancellationToken.None);
                return transaction;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment callback");
                throw new PaymentException("Failed to process payment callback", ex);
            }
        }
    }
}
