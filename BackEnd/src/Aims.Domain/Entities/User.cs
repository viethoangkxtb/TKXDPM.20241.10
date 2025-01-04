using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Add-Migration InitialCreate -OutputDir Data/Migrations -Project Aims.Infrastructure -StartupProject Aims.Api
    // Lớp User đại diện cho người dùng trong hệ thống, kế thừa từ EntityBase
    public class User : EntityBase
    {
        // Tên đăng nhập của người dùng
        public string Username { get; private set; }

        // Mật khẩu được lưu trữ dưới dạng băm
        public string Password { get; private set; }

        // Salt dùng để băm mật khẩu
        public string Salt { get; private set; }

        // Email của người dùng
        public string Email { get; private set; }

        // Tên đầy đủ của người dùng
        public string Name { get; private set; }

        // URL ảnh đại diện (có thể null)
        public string? Avatar { get; private set; }

        // Vai trò của người dùng (ví dụ: Admin, User)
        public string Role { get; private set; }

        // Giỏ hàng của người dùng
        public Cart Cart { get; private set; }

        // Trạng thái khóa tài khoản
        public bool IsLocked { get; private set; }

        // Danh sách các đơn hàng của người dùng
        private readonly List<Order> _orders;
        public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

        // Constructor mặc định private, khởi tạo các giá trị mặc định
        private User()
        {
            _orders = new List<Order>();
            Username = string.Empty;
            Password = string.Empty;
            Salt = string.Empty;
            Email = string.Empty;
            Name = string.Empty;
            Role = string.Empty;
            Avatar = null;
            Cart = new Cart(Id);
        }

        // Constructor đầy đủ, khởi tạo đối tượng với các thông tin cần thiết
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

        // Phương thức khóa tài khoản
        public void Lock()
        {
            IsLocked = true;
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức mở khóa tài khoản
        public void Unlock()
        {
            IsLocked = false;
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức thêm đơn hàng vào danh sách của người dùng
        public void AddOrder(Order order)
        {
            _orders.Add(order);
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức cập nhật thông tin cá nhân (tên và email)
        public void UpdateProfile(string name, string email)
        {
            Name = name;
            Email = email;
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức cập nhật ảnh đại diện
        public void UpdateAvatar(string avatarUrl)
        {
            Avatar = avatarUrl;
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức cập nhật mật khẩu (hashed password và salt mới)
        public void UpdatePassword(string hashedPassword, string salt)
        {
            Password = hashedPassword;
            Salt = salt;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
