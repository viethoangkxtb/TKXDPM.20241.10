using Aims.Application.Data;
using Aims.Application.DTO.Order;
using Aims.Application.Services.Invoice;
using EmailSubsystem.Interfaces;
using EmailSubsystem.Templates;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Order
{
    public class OrderService : IOrderService
    {
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IInvoiceGenerator _invoiceGenerator;
        private readonly ILogger<OrderService> _logger;
        private readonly IApplicationDbContext _context;
        public OrderService(
            IEmailService emailService,
            IConfiguration configuration,
            IInvoiceGenerator invoiceGenerator,
            ILogger<OrderService> logger,
            IApplicationDbContext context
            )
        {
            _emailService = emailService;
            _configuration = configuration;
            _invoiceGenerator = invoiceGenerator;
            _logger = logger;
            _context = context;
        }

        public async Task<IEnumerable<OrderDto>> ListOrders(Guid? userId = null, string? sessionId = null)
        {
            if (userId == null && sessionId == null)
            {
                throw new ArgumentException("Either userId or sessionId must be provided");
            }

            var orders = new List<Aims.Domain.Entities.Order>();
            if (userId != null)
            {
                if (await _context.Users.FindAsync(userId) == null)
                {
                    throw new ArgumentException("User not found");
                }
                orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Media)
                    .Include(oi =>oi.Invoice)
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();
            }
            else
            {
                orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Media)
                    .Include(oi => oi.Invoice)
                    .Where(o => o.SessionId == sessionId)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();
            }

            return orders.Select(o => new OrderDto(
                o.Id,
                o.Status,
                o.CreatedAt,
                o.Invoice?.Amount ?? 0, // Kiểm tra Invoice null
                o.OrderItems?.Select(oi => new OrderItemDto(
                    oi.MediaId,
                    oi.Media.ImageUrl,
                    oi.Media?.Name ?? "Unknown", // Kiểm tra Media null
                    oi.Quantity,
                    oi.Price
                )).ToList() ?? new List<OrderItemDto>() // Đảm bảo không null
            ));
        }

        public async Task SendOrderConfirmationEmail(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems)
        {
            try
            {
                if (order.User?.Email == null)
                    return;

                var orderItemsHtml = order.OrderItems.Select(item =>
                {
                    var media = mediaItems.First(m => m.Id == item.MediaId);
                    return $@"
                    <tr>
                        <td style='padding: 12px; border: 1px solid #dee2e6;'>{media.Name}</td>
                        <td style='padding: 12px; border: 1px solid #dee2e6;'>
                            <img src='{media.ImageUrl}' alt='{media.Name}' style='max-width: 100px;' />
                        </td>
                        <td style='padding: 12px; border: 1px solid #dee2e6; text-align: center;'>{item.Quantity}</td>
                        <td style='padding: 12px; border: 1px solid #dee2e6; text-align: right;'>{item.Price}</td>
                        <td style='padding: 12px; border: 1px solid #dee2e6; text-align: right;'>{item.Price * item.Quantity}</td>
                    </tr>";
                }).Aggregate((a, b) => a + b);

                var subtotal = order.OrderItems.Sum(item => item.Price * item.Quantity);
                var orderUrl = $"{_configuration["AppSettings:FeUrl"]}/orders/{order.Id}";

                await _emailService.SendTemplatedEmailAsync(
                    order.User.Email,
                    "OrderConfirmed",
                    new
                    {
                        CustomerName = order.User.Name,
                        OrderId = order.Id,
                        OrderItems = orderItemsHtml,
                        SubTotal = subtotal.ToString("F2"),
                        ShippingFee = order.ShippingFee.ToString("F2"),
                        Total = order.Invoice!.Amount.ToString("F2"),
                        OrderUrl = orderUrl
                    });

                _logger.LogInformation("Order confirmation email sent for order {OrderId}", order.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send order confirmation email for order {OrderId}", order.Id);
                // Don't throw - we don't want to fail the order if email fails
            }
        }

        public async Task SendPaymentSuccessEmail(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems)
        {
            try
            {
                if (order.User?.Email == null)
                    return;

                var orderUrl = $"{_configuration["AppSettings:FeUrl"]}/orders/{order.Id}";
                var pdfInvoice =await _invoiceGenerator.GenerateInvoicePdf(order, mediaItems);

                await _emailService.SendTemplatedEmailAsync(
                    order.User.Email,
                    "PaymentSuccess",
                    new
                    {
                        CustomerName = order.User.Name,
                        OrderId = order.Id,
                        Amount = order.Invoice!.Amount.ToString("F2"),
                        OrderUrl = orderUrl
                    },
                    new List<EmailAttachment>
                    {
                    new EmailAttachment
                    {
                        FileName = $"Invoice_{order.Id}.pdf",
                        Content = pdfInvoice,
                        ContentType = "application/pdf"
                    }
                    });

                _logger.LogInformation("Payment success email sent for order {OrderId}", order.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send payment success email for order {OrderId}", order.Id);
                // Don't throw - we don't want to fail the payment if email fails
            }
        }
    }
}
