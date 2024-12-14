using Aims.Application.Data;
using Aims.Application.DTO.Admin;
using Aims.Application.DTO.Order;
using Aims.Application.DTO.Users;
using Aims.Application.Jwt;
using Aims.Domain.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<AdminService> _logger;
        private readonly IEncryptor _encryptor;
        public AdminService(
            IApplicationDbContext context,
            ILogger<AdminService> logger,
            IEncryptor encryptor)
        {
            _context = context;
            _logger = logger;
            _encryptor = encryptor;
        }

        public Task DeleteUser(Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderDto>> GetAllOrders(int page, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<List<UserDashDto>> GetAllUsers(int page, int pageSize)
        {
            return await _context.Users
                .Where(u => u.Role != "Admin")
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserDashDto(
                    u.Id,
                    u.Username,
                    u.Email,
                    u.Name,
                    u.Avatar,
                    u.Role,
                    u.IsLocked))
                .ToListAsync();
        }

        public async Task LockUser(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId)
                ?? throw new DomainException("User not found");

            if (user.Role == "Admin")
                throw new DomainException("Cannot lock admin accounts");

            user.Lock();
            await _context.SaveChangesAsync(CancellationToken.None);
            _logger.LogInformation("User {UserId} has been locked", userId);
        }

        public async Task UnlockUser(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId)
                ?? throw new DomainException("User not found");

            user.Unlock();
            await _context.SaveChangesAsync(CancellationToken.None);
            _logger.LogInformation("User {UserId} has been unlocked", userId);
        }

        public async Task<DashboardStatsDto> GetDashboardStats()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalOrders = await _context.Orders.CountAsync();
            var totalRevenue = await _context.Orders
                .Where(o => o.Status == "Paid")
                .Select(o => o.Invoice!.Amount)
                .SumAsync();

            var lowStockThreshold = 10;
            var lowStockItems = await _context.Medias
                .Where(m => m.InventoryQuantity < lowStockThreshold)
                .CountAsync();

            return new DashboardStatsDto(
                TotalUsers: totalUsers,
                TotalOrders: totalOrders,
                TotalRevenue: totalRevenue,
                LowStockItems: lowStockItems
            );
        }

        public Task<OrderDto> GetOrderById(Guid orderId)
        {
            throw new NotImplementedException();
        }

        public async Task<UserDashDto> GetUserById(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new DomainException("User not found");

            return new UserDashDto(
                user.Id,
                user.Username,
                user.Email,
                user.Name,
                user.Avatar,
                user.Role,
                user.IsLocked);
        }

        public Task UpdateOrderStatus(Guid orderId, string status)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateUserRole(Guid userId, string role)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new DomainException("User not found");

            if (role != "Admin" && role != "Customer")
                throw new DomainException("Invalid role");

            // Assuming we add UpdateRole method to User entity
            ((dynamic)user).UpdateRole(role);
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        // Implement other IAdminService methods...
    }
}
