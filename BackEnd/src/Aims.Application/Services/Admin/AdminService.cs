using Aims.Application.Data;
using Aims.Application.DTO.Admin;
using Aims.Application.DTO.Order;
using Aims.Application.DTO.Users;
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

        public AdminService(
            IApplicationDbContext context,
            ILogger<AdminService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Task DeleteUser(Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderDto>> GetAllOrders(int page, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<List<UserDto>> GetAllUsers(int page, int pageSize)
        {
            var users = await _context.Users
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserDto(u.Id, u.Username, u.Email, u.Name, u.Avatar, u.Role))
                .ToListAsync();

            return users;
        }

        public async Task LockUser(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId)
                ?? throw new DomainException("User not found");

            user.Lock();
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UnlockUser(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId)
                ?? throw new DomainException("User not found");

            user.Unlock();
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public Task<DashboardStatsDto> GetDashboardStats()
        {
            throw new NotImplementedException();
        }

        public Task<OrderDto> GetOrderById(Guid orderId)
        {
            throw new NotImplementedException();
        }

        public Task<UserDto> GetUserById(Guid userId)
        {
            throw new NotImplementedException();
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
