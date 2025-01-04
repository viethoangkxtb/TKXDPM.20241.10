using Aims.Application.Data;
using Aims.Application.Services.Invoice;
using Aims.Application.Services.Order;
using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
using EmailSubsystem.Interfaces;
using EmailSubsystem.Templates;
using InterbankSubsystem.Interfaces;
using InterbankSubsystem.Momo;
using InterbankSubsystem.PayOS;
using InterbankSubsystem.Paypal;
using InterbankSubsystem.VNPay;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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
        //private readonly IPaymentGateway _paymentGateway;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PaymentService> _logger;
        private readonly IEmailService _emailService;
        private readonly IInvoiceGenerator _invoiceGenerator;
        private readonly IOrderService _order;
        //private readonly Dictionary<string, IPaymentGateway> _paymentGateways;
        public PaymentService(
            IApplicationDbContext context,
            //IPaymentGateway paymentGateway,
            IServiceProvider serviceProvider,
            ILogger<PaymentService> logger,
            IEmailService emailService,
            IInvoiceGenerator invoiceGenerator,
            IOrderService order
            //Dictionary<string, IPaymentGateway> paymentGateways
            )
        {
            _context = context;
            //_paymentGateway = paymentGateway;
            _serviceProvider = serviceProvider;
            _logger = logger;
            _emailService = emailService;
            _invoiceGenerator = invoiceGenerator;
            _order = order;
            //_paymentGateways = paymentGateways;
        }

        public async Task<string> CreatePaymentUrl(Guid orderId,  string ipAddress, string provider = "momo")
        {
            //if (!_paymentGateways.TryGetValue(provider, out var gateway))
            //    throw new PaymentException($"Payment provider {provider} not found");
            var gateway = GetPaymentGateway(provider);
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
                var response = await gateway.CreatePaymentLink(request);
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
                var gateway = GetPaymentGatewayFromCallback(callbackData);
                var response = await gateway.ProcessCallback(callbackData);
                var orderId = Guid.Parse(response.OrderId);

                var order = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderItems)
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

                if (transactionStatus == "Completed" && order.User?.Email != null)
                {
                    // Get media items for the order
                    var mediaIds = order.OrderItems.Select(i => i.MediaId).ToList();
                    var mediaItems = await _context.Medias
                        .Where(m => mediaIds.Contains(m.Id))
                        .ToListAsync();

                    await _order.SendPaymentSuccessEmail(order, mediaItems);
                }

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

        private IPaymentGateway GetPaymentGateway(string provider)
        {
            // Resolve correct gateway based on provider
            return provider.ToLower() switch
            {
                "momo" => _serviceProvider.GetRequiredService<MomoGateway>(),
                "vnpay" => _serviceProvider.GetRequiredService<VnPayGateway>(),
                "paypal" => _serviceProvider.GetRequiredService<PayPalGateway>(),
                "payos" => _serviceProvider.GetRequiredService<PayOSGateway>(),
                _ => throw new PaymentException($"Payment provider {provider} not configured")
            };
        }

        private IPaymentGateway GetPaymentGatewayFromCallback(IDictionary<string, string> callbackData)
        {
            _logger.LogInformation("Callback data received: {@CallbackData}", callbackData);

            if (callbackData.ContainsKey("vnp_ResponseCode"))
            {
                return _serviceProvider.GetRequiredService<VnPayGateway>();
            }
            else if (callbackData.ContainsKey("partnerCode"))
            {
                return _serviceProvider.GetRequiredService<MomoGateway>();
            }
            else if (callbackData.ContainsKey("token") && callbackData.ContainsKey("PayerID"))
            {
                _logger.LogInformation("Identified as PayPal callback");
                return _serviceProvider.GetRequiredService<PayPalGateway>();
            }
            else if (callbackData.ContainsKey("code") && callbackData.ContainsKey("orderCode"))
            {
                _logger.LogInformation("Identified as PayPal callback");
                return _serviceProvider.GetRequiredService<PayOSGateway>();
            }
            throw new PaymentException("Unknown payment gateway");
        }
    }
}
