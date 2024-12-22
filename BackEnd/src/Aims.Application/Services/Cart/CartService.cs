using Aims.Application.Data;
using Aims.Application.DTO.Cart;
using Aims.Application.DTO.Order;
using Aims.Application.Services.Media;
using Aims.Application.Services.Shipping;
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

    // Service implementation for managing shopping cart functionality.
    public class CartService : ICartService
    {

        // Dependencies injected through the constructor
        private readonly IApplicationDbContext _context;
        private readonly IMediaService _mediaService;
        private readonly ILogger<CartService> _logger;
        private readonly IValidator<AddToCartRequest> _addToCartValidator;
        private readonly IValidator<UpdateCartItemRequest> _updateCartItemValidator;
        private readonly IValidator<CreateOrderFromCartRequest> _createOrderValidator;
        private readonly IShippingService _shippingService;

        // Constructor for initializing CartService with dependencies.
        public CartService(
            IApplicationDbContext context,
            IMediaService mediaService,
            ILogger<CartService> logger,
            IValidator<AddToCartRequest> addToCartValidator,
            IValidator<UpdateCartItemRequest> updateCartItemValidator,
            IValidator<CreateOrderFromCartRequest> createOrderValidator,
            IShippingService shippingService)
        {
            _context = context;
            _mediaService = mediaService;
            _logger = logger;
            _addToCartValidator = addToCartValidator;
            _updateCartItemValidator = updateCartItemValidator;
            _createOrderValidator = createOrderValidator;
            _shippingService = shippingService;
        }

        // Retrieves the cart for a specific user or session and calculates the total price.
        public async Task<CartDto> GetCart(Guid? userId = null, string? sessionId = null)
        {
            var cart = await GetCartWithItems(userId, sessionId);
            var mediaIds = cart.Items.Select(i => i.MediaId).ToList();
            var mediaItems = await _mediaService.GetMediaByIds(mediaIds);

            // Map cart items to DTOs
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

            var total = cartItems.Sum(item => item.Price * item.Quantity); // Calculate total price
            return new CartDto(cart.Id, cartItems, total);
        }

        // Adds an item to the cart and validates the request.
        public async Task AddToCart(Guid? userId, string? sessionId, Guid mediaId, int quantity)
        {
            await _addToCartValidator.ValidateAndThrowAsync(new AddToCartRequest(mediaId, quantity)); // Validate request

            var media = await _mediaService.GetMediaById(mediaId)
                ?? throw new DomainException("Media not found"); // Check if media exists

            if (media.InventoryQuantity < quantity)
            {
                throw new DomainException("Not enough items in inventory"); // Check inventory availability
            }

            var cart = await GetCartWithItems(userId, sessionId); // Retrieve cart

            try
            {
                // Check if the item already exists in the cart
                var cartItem = cart.Items.FirstOrDefault(i => i.MediaId == mediaId);
                if (cartItem != null)
                {
                    cartItem.UpdateQuantity(cartItem.Quantity + quantity); // Update quantity
                }
                else
                {
                    var newCartItem = new CartItem(cart.Id, mediaId, quantity); // Add new item
                    _context.CartItems.Add(newCartItem);
                }

                await _context.SaveChangesAsync(CancellationToken.None); // Save changes
                _logger.LogInformation("Added item {MediaId} to cart {CartId}", mediaId, cart.Id); // Log operation
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding item {MediaId} to cart {CartId}", mediaId, cart.Id); // Log operation
                throw;
            }
        }

        // Updates the quantity of an item in the cart.
        public async Task UpdateCartItemQuantity(Guid? userId, string? sessionId, Guid mediaId, int quantity)
        {
            await _updateCartItemValidator.ValidateAndThrowAsync(new UpdateCartItemRequest(quantity)); // Validate request

            var cart = await GetCartWithItems(userId, sessionId); // Retrieve cart
            var cartItem = cart.Items.FirstOrDefault(i => i.MediaId == mediaId)
                ?? throw new DomainException("Item not found in cart"); // Ensure item exists

            var media = await _mediaService.GetMediaById(mediaId)
                ?? throw new DomainException("Media not found"); // Ensure media exists

            if (media.InventoryQuantity < quantity)
            {
                throw new DomainException("Not enough items in inventory"); // Check inventory
            }

            cartItem.UpdateQuantity(quantity);
            await _context.SaveChangesAsync(CancellationToken.None); // Save changes
        }

        // Removes an item from the cart.
        public async Task RemoveFromCart(Guid? userId, string? sessionId, Guid mediaId)
        {
            var cart = await GetCartWithItems(userId, sessionId); // Retrieve cart
            cart.RemoveItem(mediaId); // Remove item
            await _context.SaveChangesAsync(CancellationToken.None); // Save changes
        }

        // Clears all items from the cart.
        public async Task ClearCart(Guid? userId, string? sessionId)
        {
            var cart = await GetCartWithItems(userId, sessionId); // Retrieve cart
            cart.Clear();
            await _context.SaveChangesAsync(CancellationToken.None); // Save changes
        }

        //public async Task<OrderDto> CreateOrderFromCart(Guid? userId, string? sessionId, Dictionary<string, string> deliveryInfo, Guid[] selectedMediaIds)
        //{
        //    await _createOrderValidator.ValidateAndThrowAsync(new CreateOrderFromCartRequest(deliveryInfo, selectedMediaIds));

        //    // Get cart and validate items
        //    var cart = await GetCartWithItems(userId, sessionId);
        //    var selectedItems = cart.Items.Where(i => selectedMediaIds.Contains(i.MediaId)).ToList();

        //    if (!selectedItems.Any())
        //        throw new DomainException("No items selected for order");

        //    // Get user if authenticated
        //    User? user = null;
        //    if (userId.HasValue)
        //    {
        //        user = await _context.Users.FindAsync(userId.Value)
        //            ?? throw new DomainException("User not found");
        //    }

        //    // Calculate shipping fee
        //    var shippingRequest = new ShippingCalculationRequest(
        //        Province: deliveryInfo["province"],
        //        District: deliveryInfo["district"],
        //        IsRushShipping: bool.Parse(deliveryInfo["isRushShipping"]),
        //        Items: selectedItems.Select(i => new OrderItemDto(i.MediaId, "", i.Quantity, 0)).ToList()
        //    );

        //    var shippingCalc = await _shippingService.CalculateShippingFee(shippingRequest);

        //    // Create order
        //    var order = new Order(deliveryInfo, shippingCalc.ShippingFee, user, sessionId);

        //    // Add order items and update inventory
        //    var mediaItems = await _context.Medias
        //        .Where(m => selectedMediaIds.Contains(m.Id))
        //        .ToListAsync();

        //    foreach (var item in selectedItems)
        //    {
        //        var media = mediaItems.FirstOrDefault(m => m.Id == item.MediaId)
        //            ?? throw new DomainException($"Media {item.MediaId} not found");

        //        if (media.InventoryQuantity < item.Quantity)
        //        {
        //            throw new DomainException($"Not enough inventory for {media.Name}. Available: {media.InventoryQuantity}");
        //        }

        //        order.AddOrderItem(media, item.Quantity);
        //        media.SetInventoryQuantity(media.InventoryQuantity - item.Quantity);

        //        // Remove ordered items from cart
        //        cart.RemoveItem(item.MediaId);
        //    }

        //    // Create invoice
        //    order.CreateInvoice();

        //    // Save changes
        //    await _context.Orders.AddAsync(order);
        //    await _context.SaveChangesAsync(CancellationToken.None);

        //    // Return order DTO
        //    return new OrderDto(
        //        order.Id,
        //        order.Status,
        //        order.CreatedAt,
        //        order.Invoice!.Amount,
        //        order.OrderItems.Select(item => new OrderItemDto(
        //            item.MediaId,
        //            mediaItems.First(m => m.Id == item.MediaId).Name,
        //            item.Quantity,
        //            item.Price
        //        )).ToList()
        //    );
        //}

        // Retrieves the cart with associated items, creating a new cart if none exists.
        private async Task<Domain.Entities.Cart> GetCartWithItems(Guid? userId = null, string? sessionId = null)
        {
            var query = _context.Carts.Include(c => c.Items);

            if (userId.HasValue)
            {
                return await query.FirstOrDefaultAsync(c => c.UserId == userId)
                    ?? throw new DomainException("Cart not found");
            }
            else if (!string.IsNullOrEmpty(sessionId))
            {
                var cart = await query.FirstOrDefaultAsync(c => c.SessionId == sessionId);
                if (cart == null)
                {
                    cart = new Domain.Entities.Cart(null, sessionId);
                    await _context.Carts.AddAsync(cart);
                    await _context.SaveChangesAsync(CancellationToken.None);
                }
                return cart;
            }
            else
            {
                throw new DomainException("Either userId or sessionId must be provided");
            }
        }
    }
}
