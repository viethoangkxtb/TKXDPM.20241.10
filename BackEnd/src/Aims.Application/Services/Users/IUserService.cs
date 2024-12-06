using Aims.Application.DTO.Cart;
using Aims.Application.DTO.Order;
using Aims.Application.DTO.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Users
{
    public interface IUserService
    {
        Task<UserDto> GetProfile(Guid userId);
        Task UpdateProfile(Guid userId, string name, string email);
        Task UpdateAvatar(Guid userId, string avatarUrl);
        Task UpdatePassword(Guid userId, string currentPassword, string newPassword);
        Task<List<OrderDto>> GetOrderHistory(Guid userId);
        Task<CartDto> GetCart(Guid userId);
        Task AddToCart(Guid userId, Guid mediaId, int quantity);
        Task RemoveFromCart(Guid userId, Guid mediaId);
        Task ClearCart(Guid userId);
    }
}
