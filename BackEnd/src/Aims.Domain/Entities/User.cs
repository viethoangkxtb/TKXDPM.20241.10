using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    //Add-Migration InitialCreate -OutputDir Data/Migrations -Project Aims.Infrastructure -StartupProject Aims.Api

    public class User : EntityBase
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string Salt { get; private set; }
        public string Email { get; private set; }
        public string Name { get; private set; }
        public string? Avatar { get; private set; }
        public string Role { get; private set; }
        public Cart Cart { get; private set; }

        public bool IsLocked { get; private set; }

        public void Lock()
        {
            IsLocked = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Unlock()
        {
            IsLocked = false;
            UpdatedAt = DateTime.UtcNow;
        }
        private readonly List<Order> _orders;
        public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();
        private User() {
            _orders = new List<Order>();
            Username = string.Empty;
            Password = string.Empty;
            Salt = string.Empty;
            Email = string.Empty;
            Name = string.Empty;
            Role = string.Empty;
            Avatar = null;
            Role = string.Empty;
            Cart = new Cart(Id);
        }

        public User(string username, string password, string salt, string email, string name, string role)
        : this()
        {
            Username = username;
            Password = password;
            Salt = salt;
            Email = email;
            Name = name;
            Role = role;
            Cart = new Cart(Id);
        }

        public void AddOrder(Order order)
        {
            _orders.Add(order);
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateProfile(string name, string email)
        {
            Name = name;
            Email = email;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateAvatar(string avatarUrl)
        {
            Avatar = avatarUrl;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdatePassword(string hashedPassword, string salt)
        {
            Password = hashedPassword;
            Salt = salt;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
