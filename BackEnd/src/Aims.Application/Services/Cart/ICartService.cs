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
    public interface ICartService
    {
        Task<CartDto> GetCart(Guid? userId = null, string? sessionId = null);
        Task AddToCart(Guid? userId, string? sessionId, Guid mediaId, int quantity);
        Task RemoveFromCart(Guid? userId, string? sessionId, Guid mediaId);
        Task UpdateCartItemQuantity(Guid? userId, string? sessionId, Guid mediaId, int quantity);
        Task ClearCart(Guid? userId, string? sessionId);
        //Task<OrderDto> CreateOrderFromCart(Guid? userId, string? sessionId, Dictionary<string, string> deliveryInfo, Guid[] selectedMediaIds);
    }
}
