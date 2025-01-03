using Aims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Aims.Domain.Tests.Entities
{
    public class UserTests
    {
        [Fact]
        public void CreateUser_WithValidData_Success()
        {
            // Arrange & Act
            var user = new User(
                "testuser",
                "hashedpassword",
                "salt",
                "test@email.com",
                "Test User",
                "Customer"
            );

            // Assert
            Assert.NotNull(user);
            Assert.Equal("testuser", user.Username);
            Assert.Equal("Customer", user.Role);
            Assert.NotNull(user.Cart);
        }

        [Fact]
        public void LockUser_Success()
        {
            // Arrange
            var user = new User(
                "testuser",
                "hashedpassword",
                "salt",
                "test@email.com",
                "Test User",
                "Customer"
            );

            // Act
            user.Lock();

            // Assert
            Assert.True(user.IsLocked);
        }

        [Fact]
        public void UnlockUser_Success()
        {
            // Arrange
            var user = new User(
                "testuser",
                "hashedpassword",
                "salt",
                "test@email.com",
                "Test User",
                "Customer"
            );
            user.Lock();

            // Act
            user.Unlock();

            // Assert
            Assert.False(user.IsLocked);
        }

        [Fact]
        public void UpdateProfile_Success()
        {
            // Arrange
            var user = new User(
                "testuser",
                "hashedpassword",
                "salt",
                "test@email.com",
                "Test User",
                "Customer"
            );

            // Act
            user.UpdateProfile("New Name", "new@email.com");

            // Assert
            Assert.Equal("New Name", user.Name);
            Assert.Equal("new@email.com", user.Email);
        }
    }
}
