using Aims.Application.DTO.Admin;
using Aims.Application.DTO.Order;
using Aims.Application.DTO.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Admin
{
    public interface IAdminService
    {
        Task<List<UserDashDto>> GetAllUsers(int page, int pageSize);
        Task<UserDashDto> GetUserById(Guid userId);
        Task UpdateUserRole(Guid userId, string role);
        Task DeleteUser(Guid userId);
        Task<List<OrderDto>> GetAllOrders(int page, int pageSize);
        Task<OrderDto> GetOrderById(Guid orderId);
        Task UpdateOrderStatus(Guid orderId, string status);
        Task<DashboardStatsDto> GetDashboardStats();
        Task LockUser(Guid userId);
        Task UnlockUser(Guid userId);
    }
}
