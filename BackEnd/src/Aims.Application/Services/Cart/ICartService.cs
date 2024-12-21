using Aims.Application.DTO.Cart;
using Aims.Application.DTO.Order;
using Aims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Cart
{
    // Interface for Cart service providing methods to manage shopping cart functionality.
    public interface ICartService
    {
        // Retrieves the cart for a specific user or session.
        Task<CartDto> GetCart(Guid? userId = null, string? sessionId = null);

        // Adds an item to the cart for a specific user or session.
        Task AddToCart(Guid? userId, string? sessionId, Guid mediaId, int quantity);

        // Removes an item from the cart for a specific user or session.
        Task RemoveFromCart(Guid? userId, string? sessionId, Guid mediaId);

        // Updates the quantity of a specific item in the cart.
        Task UpdateCartItemQuantity(Guid? userId, string? sessionId, Guid mediaId, int quantity);

        // Clears all items from the cart for a specific user or session.
        Task ClearCart(Guid? userId, string? sessionId);
        //Task<OrderDto> CreateOrderFromCart(Guid? userId, string? sessionId, Dictionary<string, string> deliveryInfo, Guid[] selectedMediaIds);
    }
}
