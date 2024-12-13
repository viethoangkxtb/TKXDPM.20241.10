using Aims.Application.Data;
using Aims.Application.DTO.Cart;
using Aims.Application.DTO.Order;
using Aims.Application.Services.Media;
using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Cart
{
    public class CartService : ICartService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMediaService _mediaService;
        private readonly ILogger<CartService> _logger;
        private readonly IValidator<AddToCartRequest> _addToCartValidator;
        private readonly IValidator<UpdateCartItemRequest> _updateCartItemValidator;
        private readonly IValidator<CreateOrderFromCartRequest> _createOrderValidator;
        public CartService(
            IApplicationDbContext context,
            IMediaService mediaService,
            ILogger<CartService> logger,
            IValidator<AddToCartRequest> addToCartValidator,
        IValidator<UpdateCartItemRequest> updateCartItemValidator,
        IValidator<CreateOrderFromCartRequest> createOrderValidator
            )
        {
            _context = context;
            _mediaService = mediaService;
            _logger = logger;
            _addToCartValidator = addToCartValidator;
            _updateCartItemValidator = updateCartItemValidator;
            _createOrderValidator = createOrderValidator;
        }

        public async Task<CartDto> GetCart(Guid userId)
        {
            var cart = await GetCartWithItems(userId);
            var mediaIds = cart.Items.Select(i => i.MediaId).ToList();
            var mediaItems = await _mediaService.GetMediaByIds(mediaIds);

            var cartItems = cart.Items.Select(item =>
            {
                var media = mediaItems.First(m => m.Id == item.MediaId);
                return new CartItemDto(
                    media.Id,
                    media.Name,
                    item.Quantity,
                    media.Price
                );
            }).ToList();

            var total = cartItems.Sum(item => item.Price * item.Quantity);
            return new CartDto(cart.Id, cartItems, total);
        }

        public async Task AddToCart(Guid userId, Guid mediaId, int quantity)
        {
            await _addToCartValidator.ValidateAndThrowAsync(new AddToCartRequest(mediaId, quantity));
            var media = await _mediaService.GetMediaById(mediaId)
                ?? throw new DomainException("Media not found");

            if (media.InventoryQuantity < quantity)
            {
                throw new DomainException("Not enough items in inventory");
            }

            // Load cart with tracking
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId)
                ?? throw new DomainException("Cart not found");

            try
            {
                var cartItem = cart.Items.FirstOrDefault(i => i.MediaId == mediaId);
                if (cartItem != null)
                {
                    cartItem.UpdateQuantity(cartItem.Quantity + quantity);
                }
                else
                {
                    // Create new cart item and explicitly set the Cart
                    var newCartItem = new CartItem(cart.Id, mediaId, quantity);

                    _context.CartItems.Add(newCartItem);
                }

                await _context.SaveChangesAsync(CancellationToken.None);
                _logger.LogInformation("Added item {MediaId} to cart {CartId}", mediaId, cart.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding item {MediaId} to cart {CartId}", mediaId, cart.Id);
                throw;
            }
        }

        public async Task UpdateCartItemQuantity(Guid userId, Guid mediaId, int quantity)
        {
            await _updateCartItemValidator.ValidateAndThrowAsync(new UpdateCartItemRequest(quantity));

            var cart = await GetCartWithItems(userId);
            var cartItem = cart.Items.FirstOrDefault(i => i.MediaId == mediaId)
                ?? throw new DomainException("Item not found in cart");

            var media = await _mediaService.GetMediaById(mediaId)
                ?? throw new DomainException("Media not found");

            if (media.InventoryQuantity < quantity)
            {
                throw new DomainException("Not enough items in inventory");
            }

            cartItem.UpdateQuantity(quantity);
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public async Task RemoveFromCart(Guid userId, Guid mediaId)
        {
            var cart = await GetCartWithItems(userId);
            cart.RemoveItem(mediaId);
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public async Task ClearCart(Guid userId)
        {
            var cart = await GetCartWithItems(userId);
            cart.Clear();
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public async Task<OrderDto> CreateOrderFromCart(Guid userId, Dictionary<string, string> deliveryInfo, Guid[] selectedMediaIds)
        {
            await _createOrderValidator.ValidateAndThrowAsync(new CreateOrderFromCartRequest(deliveryInfo, selectedMediaIds));
            // Get cart and validate items
            var cart = await GetCartWithItems(userId);
            var selectedItems = cart.Items.Where(i => selectedMediaIds.Contains(i.MediaId)).ToList();

            if (!selectedItems.Any())
                throw new DomainException("No items selected for order");

            // Get user
            var user = await _context.Users.FindAsync(userId)
                ?? throw new DomainException("User not found");

            // Get media items for pricing
            var mediaItems = await _mediaService.GetMediaByIds(selectedItems.Select(i => i.MediaId));

            // Create order
            var order = new Order(deliveryInfo, CalculateShippingFee(selectedItems), user);

            // Add order items
            foreach (var item in selectedItems)
            {
                var media = mediaItems.First(m => m.Id == item.MediaId);
                order.AddOrderItem(
                    await _context.Medias.FindAsync(item.MediaId)
                        ?? throw new DomainException($"Media {item.MediaId} not found"),
                    item.Quantity
                );

                // Remove ordered items from cart
                cart.RemoveItem(item.MediaId);
            }

            // Create invoice
            order.CreateInvoice();

            // Save changes
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync(CancellationToken.None);

            // Return order DTO
            return new OrderDto(
                order.Id,
                order.Status,
                order.CreatedAt,
                order.Invoice!.Amount,
                order.OrderItems.Select(item => new OrderItemDto(
                    item.MediaId,
                    mediaItems.First(m => m.Id == item.MediaId).Name,
                    item.Quantity,
                    item.Price
                )).ToList()
            );
        }

        private async Task<Domain.Entities.Cart> GetCartWithItems(Guid userId)
        {
            return await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId)
                ?? throw new DomainException("Cart not found");
        }

        private decimal CalculateShippingFee(List<CartItem> items)
        {
            // Simple shipping fee calculation based on number of items
            var totalItems = items.Sum(i => i.Quantity);
            return totalItems * 0.5m; // $0.50 per item
        }
    }
}
