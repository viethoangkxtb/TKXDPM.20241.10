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
        Task<CartDto> GetCart(Guid userId);
        Task AddToCart(Guid userId, Guid mediaId, int quantity);
        Task RemoveFromCart(Guid userId, Guid mediaId);
        Task UpdateCartItemQuantity(Guid userId, Guid mediaId, int quantity);
        Task ClearCart(Guid userId);
        Task<OrderDto> CreateOrderFromCart(Guid userId, Dictionary<string, string> deliveryInfo, Guid[] selectedMediaIds);
    }
}
