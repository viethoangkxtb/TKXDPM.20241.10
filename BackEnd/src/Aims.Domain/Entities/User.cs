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

        private User() { }

        public User(string username, string password, string salt, string email, string name, string role)
        {
            Username = username;
            Password = password;
            Salt = salt;
            Email = email;
            Name = name;
            Role = role;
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
