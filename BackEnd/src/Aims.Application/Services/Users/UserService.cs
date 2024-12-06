using Aims.Application.Data;
using Aims.Application.DTO.Cart;
using Aims.Application.DTO.Order;
using Aims.Application.DTO.Users;
using Aims.Application.Jwt;
using Aims.Domain.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Aims.Application.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IApplicationDbContext _context;
        private readonly IEncryptor _encryptor;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IApplicationDbContext context,
            IEncryptor encryptor,
            ILogger<UserService> logger)
        {
            _context = context;
            _encryptor = encryptor;
            _logger = logger;
        }

        public async Task<UserDto> GetProfile(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new DomainException("User not found");

            return new UserDto(user.Id, user.Username, user.Email, user.Name, user.Avatar, user.Role);
        }

        public async Task UpdateProfile(Guid userId, string name, string email)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new DomainException("User not found");

            user.UpdateProfile(name, email);
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateAvatar(Guid userId, string avatarUrl)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new DomainException("User not found");

            user.UpdateAvatar(avatarUrl);
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdatePassword(Guid userId, string currentPassword, string newPassword)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new DomainException("User not found");

            var currentHash = _encryptor.GetHash(currentPassword, user.Salt);
            if (currentHash != user.Password)
                throw new DomainException("Invalid current password");

            var newSalt = _encryptor.GetSalt();
            var newHash = _encryptor.GetHash(newPassword, newSalt);
            user.UpdatePassword(newHash, newSalt);
            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public Task<List<OrderDto>> GetOrderHistory(Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<CartDto> GetCart(Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task AddToCart(Guid userId, Guid mediaId, int quantity)
        {
            throw new NotImplementedException();
        }

        public Task RemoveFromCart(Guid userId, Guid mediaId)
        {
            throw new NotImplementedException();
        }

        public Task ClearCart(Guid userId)
        {
            throw new NotImplementedException();
        }

        // Implement other IUserService methods...
    }
}
