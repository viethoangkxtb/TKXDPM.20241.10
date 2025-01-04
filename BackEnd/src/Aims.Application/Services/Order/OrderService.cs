using Aims.Application.Data;
using Aims.Application.DTO.Order;
using Aims.Application.Services.Invoice;
using Aims.Application.Services.Shipping;
using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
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
using static System.Net.WebRequestMethods;

namespace Aims.Application.Services.Order
{
    public class OrderService : IOrderService
    {
        private readonly IEmailService _emailService; // Email service for sending emails
        private readonly IConfiguration _configuration; // Configuration to access application settings
        private readonly IInvoiceGenerator _invoiceGenerator; // Service for generating invoices
        private readonly ILogger<OrderService> _logger; // Logger for logging events
        private readonly IApplicationDbContext _context; // Database context for accessing order data
        private readonly IShippingService _shippingService;
        // Constructor to initialize dependencies
        public OrderService(
            IEmailService emailService,
            IConfiguration configuration,
            IInvoiceGenerator invoiceGenerator,
            ILogger<OrderService> logger,
            IApplicationDbContext context,
            IShippingService shippingService
            )
        {
            _emailService = emailService;
            _configuration = configuration;
            _invoiceGenerator = invoiceGenerator;
            _logger = logger;
            _context = context;
            _shippingService = shippingService;
        }

        public async Task<bool> CancelOrder(Guid orderId, Guid? userId = null, string? sessionId = null)
        {
            try
            {
                if (!userId.HasValue && string.IsNullOrEmpty(sessionId))
                    throw new DomainException("Either userId or sessionId must be provided");

                // Get order with items and media
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Media)
                    .Include(o => o.User)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null)
                    throw new DomainException("Order not found");

                // Verify ownership
                if (userId.HasValue && order.UserId != userId)
                {
                    throw new DomainException("Unauthorized to cancel this order");
                }
                else if (!string.IsNullOrEmpty(sessionId) && order.SessionId != sessionId)
                {
                    throw new DomainException("Unauthorized to cancel this order");
                }

                if (!order.CanBeCancelled())
                    throw new DomainException("Order cannot be cancelled");

                // Cancel order and restore inventory
                order.Cancel();
                order.RestoreInventory();

                await _context.SaveChangesAsync(CancellationToken.None);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling order {OrderId}", orderId);
                throw;
            }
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
                string recipientEmail="";
                string recipientName="";

                if (order.User != null)
                {
                    recipientEmail = order.User.Email;
                    recipientName = order.User.Name;
                }
                else if (order.DeliveryInfo.TryGetValue("email", out var guestEmail) &&
                         order.DeliveryInfo.TryGetValue("username", out var guestName))
                {
                    recipientEmail = guestEmail;
                    recipientName = guestName;
                }
                var cancellationUrl = "";
                if (order.UserId.HasValue)
                {
                    cancellationUrl = $"https://aims.maiminhhoang.id.vn/api/v1/PlaceOrder/cancel?orderId={order.Id}&userId={order.UserId}";
                }
                else
                {
                    cancellationUrl = $"https://aims.maiminhhoang.id.vn/api/v1/PlaceOrder/cancel?orderId={order.Id}&sessionId={order.SessionId}";
                }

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
                if (recipientEmail.Length>0 & recipientName.Length>0)
                {
                    await _emailService.SendTemplatedEmailAsync(
                        recipientEmail,
                        "OrderConfirmed",
                        new
                        {
                            CustomerName = recipientName ,
                            OrderId = order.Id,
                            OrderItems = orderItemsHtml,
                            SubTotal = subtotal.ToString("F2"),
                            VAT = (subtotal * 0.1m).ToString("F2"),
                            ShippingFee = order.ShippingFee.ToString("F2"),
                            Total = order.Invoice!.Amount.ToString("F2"),
                            OrderUrl = orderUrl,
                            CancellationUrl = cancellationUrl
                        });

                    _logger.LogInformation("Order confirmation email sent for order {OrderId}", order.Id);
                }
            }
            catch (Exception ex)
            {
                // Log error and don't fail the order if the email fails
                _logger.LogError(ex, "Failed to send order confirmation email for order {OrderId}", order.Id);
            }
        }

        // Method to send a payment success email to the user with the invoice attached
        public async Task SendPaymentSuccessEmail(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems)
        {
            try
            {
                string recipientEmail = "";
                string recipientName = "";

                if (order.User != null)
                {
                    recipientEmail = order.User.Email;
                    recipientName = order.User.Name;
                }
                else if (order.DeliveryInfo.TryGetValue("email", out var guestEmail) &&
                         order.DeliveryInfo.TryGetValue("username", out var guestName))
                {
                    recipientEmail = guestEmail;
                    recipientName = guestName;
                }
                else
                {
                    return;
                }

                var orderUrl = $"{_configuration["AppSettings:FeUrl"]}/orders/{order.Id}";
                
                // Generate PDF invoice for the order
                var pdfInvoice =await _invoiceGenerator.GenerateInvoicePdf(order, mediaItems);

                // Send the payment success email with invoice attached
                await _emailService.SendTemplatedEmailAsync(
                    recipientEmail,
                    "PaymentSuccess",
                    new
                    {
                        CustomerName = recipientName,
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

            }
        }

        public async Task<OrderDto> CreateOrder(PlaceOrderRequest request, Guid? userId, string? sessionId)
        {
            // Get user if authenticated
            User? user = null;
            if (userId.HasValue)
            {
                user = await _context.Users.FindAsync(userId.Value)
                    ?? throw new DomainException("User not found");
            }

            // Calculate shipping fee
            var shippingCalc = await _shippingService.CalculateShippingFee(new ShippingCalculationRequest(
                Province: request.DeliveryInfo["province"],
                District: request.DeliveryInfo["district"],
                IsRushShipping: bool.Parse(request.DeliveryInfo["isRushShipping"]),
                Items: request.Items.Select(i => new OrderItemDto(i.MediaId, "", "", i.Quantity, 0)).ToList()
            ));

            // Create order
            var order = new Domain.Entities.Order(request.DeliveryInfo, shippingCalc.ShippingFee, user, sessionId);

            // Get media items
            var mediaIds = request.Items.Select(i => i.MediaId).ToList();
            var mediaItems = await _context.Medias
                .Where(m => mediaIds.Contains(m.Id))
                .ToListAsync();

            // Add order items
            foreach (var item in request.Items)
            {
                var media = mediaItems.FirstOrDefault(m => m.Id == item.MediaId)
                    ?? throw new DomainException($"Media {item.MediaId} not found");

                if (media.InventoryQuantity < item.Quantity)
                {
                    throw new DomainException($"Not enough inventory for {media.Name}. Available: {media.InventoryQuantity}");
                }

                order.AddOrderItem(media, item.Quantity);

                // Update inventory
                media.SetInventoryQuantity(media.InventoryQuantity - item.Quantity);
            }


            // Create invoice
            order.CreateInvoice(shippingCalc.Total);
            var cart = await _context.Carts
                   .Include(c => c.Items)
                   .FirstOrDefaultAsync(c => (c.UserId != null && c.UserId == order.UserId) || (c.SessionId != null && c.SessionId == order.SessionId));
            foreach (var item in order.OrderItems)
            {
                if (cart != null)
                {
                    var cartId = cart.Id;
                    var cartItem = cart.Items.FirstOrDefault(i => i.MediaId == item.MediaId);
                    if (cartItem != null)
                    {
                        _context.CartItems.Remove(cartItem);
                    }

                }
            }
            // Save changes
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync(CancellationToken.None);

            // Send email notification if user is authenticated
            // Send order confirmation email
            await SendOrderConfirmationEmail(order, mediaItems);
            // Return order DTO
            return new OrderDto(
                order.Id,
                order.Status,
                order.CreatedAt,
                order.Invoice!.Amount,
                order.OrderItems.Select(item => new OrderItemDto(
                    item.MediaId,
                    mediaItems.First(m => m.Id == item.MediaId).ImageUrl,
                    mediaItems.First(m => m.Id == item.MediaId).Name,
                    item.Quantity,
                    item.Price
                )).ToList()
            );
        }
    }
}
