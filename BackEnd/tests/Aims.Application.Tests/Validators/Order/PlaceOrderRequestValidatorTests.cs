using Xunit;
using FluentValidation.TestHelper;
using Aims.Application.Validators.Order;
using Aims.Application.DTO.Order;

namespace Aims.Application.Tests.Validators.Order
{
    public class PlaceOrderRequestValidatorTests
    {
        private readonly PlaceOrderRequestValidator _validator;
        private readonly Dictionary<string, string> _validDeliveryInfo;
        private readonly List<OrderItemRequest> _validItems;

        public PlaceOrderRequestValidatorTests()
        {
            _validator = new PlaceOrderRequestValidator();

            // Setup valid delivery info
            _validDeliveryInfo = new Dictionary<string, string>
            {
                {"phoneNumber", "0123456789"},
                {"username", "John Smith"},
                {"village", "Test Village"},
                {"district", "Test District"},
                {"province", "Hà Nội"},
                {"isRushShipping", "false"}
            };

            // Setup valid items
            _validItems = new List<OrderItemRequest>
            {
                new OrderItemRequest { MediaId = Guid.NewGuid(), Quantity = 1 }
            };
        }


        [Theory]
        [InlineData("phoneNumber")]
        [InlineData("username")]
        [InlineData("village")]
        [InlineData("district")]
        [InlineData("province")]
        public async Task DeliveryInfo_MissingRequiredField_ShouldHaveError(string missingField)
        {
            // Arrange
            var deliveryInfo = new Dictionary<string, string>(_validDeliveryInfo);
            deliveryInfo.Remove(missingField);

            var request = new PlaceOrderRequest
            {
                DeliveryInfo = deliveryInfo,
                Items = _validItems
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.DeliveryInfo);
        }

        [Fact]
        public async Task DeliveryInfo_InvalidPhoneNumber_ShouldHaveError()
        {
            // Arrange
            var deliveryInfo = new Dictionary<string, string>(_validDeliveryInfo);
            deliveryInfo["phoneNumber"] = "invalid-phone";

            var request = new PlaceOrderRequest
            {
                DeliveryInfo = deliveryInfo,
                Items = _validItems
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.DeliveryInfo)
                 .WithErrorMessage("Invalid phone number format");
        }

        [Fact]
        public async Task DeliveryInfo_InvalidUsername_ShouldHaveError()
        {
            // Arrange
            var deliveryInfo = new Dictionary<string, string>(_validDeliveryInfo);
            deliveryInfo["username"] = "123"; // Invalid username with numbers

            var request = new PlaceOrderRequest
            {
                DeliveryInfo = deliveryInfo,
                Items = _validItems
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.DeliveryInfo)
                 .WithErrorMessage("Invalid username format");
        }

        [Fact]
        public async Task Items_Empty_ShouldHaveError()
        {
            // Arrange
            var request = new PlaceOrderRequest
            {
                DeliveryInfo = _validDeliveryInfo,
                Items = new List<OrderItemRequest>()
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Items)
                 .WithErrorMessage("Order must contain at least one item");
        }

        [Fact]
        public async Task Items_TooMany_ShouldHaveError()
        {
            // Arrange
            var items = Enumerable.Range(0, 101)
                .Select(_ => new OrderItemRequest { MediaId = Guid.NewGuid(), Quantity = 1 })
                .ToList();

            var request = new PlaceOrderRequest
            {
                DeliveryInfo = _validDeliveryInfo,
                Items = items
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Items)
                 .WithErrorMessage("Cannot order more than 100 different items");
        }

        [Fact]
        public async Task Request_Valid_ShouldNotHaveError()
        {
            // Arrange
            var request = new PlaceOrderRequest
            {
                DeliveryInfo = _validDeliveryInfo,
                Items = _validItems
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}