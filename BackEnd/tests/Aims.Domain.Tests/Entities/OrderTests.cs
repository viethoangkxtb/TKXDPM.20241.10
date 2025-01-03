using Aims.Domain.Common.Exceptions   ;
using Aims.Domain.Entities;
using Xunit;

namespace Aims.Domain.Tests.Entities
{

    public class OrderTests
    {
        [Fact]
        public void CreateOrder_WithValidData_CreatesOrder()
        {
            // Arrange
            var deliveryInfo = new Dictionary<string, string>
        {
            { "phoneNumber", "0123456789" },
            { "username", "Test User" },
            { "village", "Test Village" },
            { "district", "Test District" },
            { "province", "Hà Nội" },
            { "isRushShipping", "false" }
        };

            // Act
            var order = new Order(deliveryInfo, 10.0m, sessionId: "test-session");

            // Assert
            Assert.NotNull(order);
            Assert.Equal("Created", order.Status);
            Assert.Equal(10.0m, order.ShippingFee);
            Assert.False(order.IsRushShipping);
        }

        [Fact]
        public void CreateOrder_WithInvalidDeliveryInfo_ThrowsDomainException()
        {
            // Arrange
            var deliveryInfo = new Dictionary<string, string>();

            // Act & Assert
            Assert.Throws<DomainException>(() =>
                new Order(deliveryInfo, 10.0m, sessionId: "test-session"));
        }

        [Fact]
        public void AddOrderItem_WithValidData_AddsItem()
        {
            // Arrange
            var order = new Order(
                new Dictionary<string, string>
                {
                { "phoneNumber", "0123456789" },
                { "username", "Test User" },
                { "village", "Test Village" },
                { "district", "Test District" },
                { "province", "Hà Nội" },
                { "isRushShipping", "false" }
                },
                10.0m,
                sessionId: "test-session"
            );

            var media = new Book("Test Book", "Author", "Publisher", "image.jpg", 100m, 200);
            media.SetInventoryQuantity(10);

            // Act
            order.AddOrderItem(media, 2);

            // Assert
            Assert.Single(order.OrderItems);
            Assert.Equal(2, order.OrderItems.First().Quantity);
            Assert.Equal(100m, order.OrderItems.First().Price);
        }

        [Fact]
        public void CancelOrder_WhenPending_Succeeds()
        {
            // Arrange
            var order = new Order(
                new Dictionary<string, string>
                {
                { "phoneNumber", "0123456789" },
                { "username", "Test User" },
                { "village", "Test Village" },
                { "district", "Test District" },
                { "province", "Hà Nội" },
                { "isRushShipping", "false" }
                },
                10.0m,
                sessionId: "test-session"
            );

            // Act
            order.Cancel();

            // Assert
            Assert.Equal("Cancelled", order.Status);
        }

        [Fact]
        public void CreateInvoice_Success()
        {
            // Arrange
            var order = new Order(
                new Dictionary<string, string>
                {
                { "phoneNumber", "0123456789" },
                { "username", "Test User" },
                { "village", "Test Village" },
                { "district", "Test District" },
                { "province", "Hà Nội" },
                { "isRushShipping", "false" }
                },
                10.0m,
                sessionId: "test-session"
            );

            // Act
            order.CreateInvoice(110.0m);

            // Assert
            Assert.NotNull(order.Invoice);
            Assert.Equal(110.0m, order.Invoice.Amount);
        }
    }

}
