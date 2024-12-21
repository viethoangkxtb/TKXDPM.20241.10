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
        private readonly IEmailService _emailService; // Email service for sending emails
        private readonly IConfiguration _configuration; // Configuration to access application settings
        private readonly IInvoiceGenerator _invoiceGenerator; // Service for generating invoices
        private readonly ILogger<OrderService> _logger; // Logger for logging events
        private readonly IApplicationDbContext _context; // Database context for accessing order data
        
        // Constructor to initialize dependencies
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

        // Method to list orders for a specific user or session
        public async Task<IEnumerable<OrderDto>> ListOrders(Guid? userId = null, string? sessionId = null)
        {
            // Check if either userId or sessionId is provided
            if (userId == null && sessionId == null)
            {
                throw new ArgumentException("Either userId or sessionId must be provided");
            }

            var orders = new List<Aims.Domain.Entities.Order>();

            // If userId is provided, fetch orders for the user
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
                // If sessionId is provided, fetch orders for the session
                orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Media)
                    .Include(oi => oi.Invoice)
                    .Where(o => o.SessionId == sessionId)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();
            }

            // Map orders to OrderDto for the response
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

        // Method to send an order confirmation email to the user
        public async Task SendOrderConfirmationEmail(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems)
        {
            try
            {
                // Check if the user has a valid email
                if (order.User?.Email == null)
                    return;

                // Build the HTML table for order items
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

                // Calculate subtotal and prepare the order URL
                var subtotal = order.OrderItems.Sum(item => item.Price * item.Quantity);
                var orderUrl = $"{_configuration["AppSettings:FeUrl"]}/orders/{order.Id}";

                // Send the order confirmation email using a template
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
                // Log error and don't fail the order if the email fails
                _logger.LogError(ex, "Failed to send order confirmation email for order {OrderId}", order.Id);
                // Don't throw - we don't want to fail the order if email fails :)))
            }
        }

        // Method to send a payment success email to the user with the invoice attached
        public async Task SendPaymentSuccessEmail(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems)
        {
            try
            {
                // Check if the user has a valid email
                if (order.User?.Email == null)
                    return;

                var orderUrl = $"{_configuration["AppSettings:FeUrl"]}/orders/{order.Id}";
                
                // Generate PDF invoice for the order
                var pdfInvoice =await _invoiceGenerator.GenerateInvoicePdf(order, mediaItems);

                // Send the payment success email with invoice attached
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

                // Log error and don't fail the payment if the email fails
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
