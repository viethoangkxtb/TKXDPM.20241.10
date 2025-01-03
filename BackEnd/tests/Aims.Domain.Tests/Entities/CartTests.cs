using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Aims.Domain.Tests.Entities
{
    public class CartTests
    {
        [Fact]
        public void CreateCart_WithSessionId_Success()
        {
            // Arrange & Act
            var cart = new Cart(sessionId: "test-session");

            // Assert
            Assert.NotNull(cart);
            Assert.Equal("test-session", cart.SessionId);
        }

        [Fact]
        public void CreateCart_WithoutSessionIdOrUserId_ThrowsDomainException()
        {
            // Act & Assert
            Assert.Throws<DomainException>(() => new Cart());
        }

        [Fact]
        public void AddItem_Success()
        {
            // Arrange
            var cart = new Cart(sessionId: "test-session");
            var mediaId = Guid.NewGuid();

            // Act
            cart.AddItem(mediaId, 2);

            // Assert
            Assert.Single(cart.Items);
            Assert.Equal(2, cart.Items.First().Quantity);
        }

        [Fact]
        public void AddItem_InvalidQuantity_ThrowsDomainException()
        {
            // Arrange
            var cart = new Cart(sessionId: "test-session");
            var mediaId = Guid.NewGuid();

            // Act & Assert
            Assert.Throws<DomainException>(() => cart.AddItem(mediaId, 0));
        }

        [Fact]
        public void RemoveItem_Success()
        {
            // Arrange
            var cart = new Cart(sessionId: "test-session");
            var mediaId = Guid.NewGuid();
            cart.AddItem(mediaId, 1);

            // Act
            cart.RemoveItem(mediaId);

            // Assert
            Assert.Empty(cart.Items);
        }

        [Fact]
        public void Clear_Success()
        {
            // Arrange
            var cart = new Cart(sessionId: "test-session");
            cart.AddItem(Guid.NewGuid(), 1);
            cart.AddItem(Guid.NewGuid(), 2);

            // Act
            cart.Clear();

            // Assert
            Assert.Empty(cart.Items);
        }
    }

}
