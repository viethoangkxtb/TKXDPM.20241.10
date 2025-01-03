using Xunit;
using FluentValidation.TestHelper;
using Aims.Application.Validators.Order;
using Aims.Application.DTO.Order;

namespace Aims.Application.Tests.Validators.Order
{
    public class OrderItemRequestValidatorTests
    {
        private readonly OrderItemRequestValidator _validator;

        public OrderItemRequestValidatorTests()
        {
            _validator = new OrderItemRequestValidator();
        }

        [Fact]
        public async Task MediaId_Empty_ShouldHaveError()
        {
            // Arrange
            var request = new OrderItemRequest { MediaId = Guid.Empty, Quantity = 1 };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.MediaId)
                 .WithErrorMessage("MediaId is required");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task Quantity_LessThanOne_ShouldHaveError(int quantity)
        {
            // Arrange
            var request = new OrderItemRequest
            {
                MediaId = Guid.NewGuid(),
                Quantity = quantity
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Quantity)
                 .WithErrorMessage("Quantity must be greater than 0");
        }

        [Fact]
        public async Task Quantity_MoreThan100_ShouldHaveError()
        {
            // Arrange
            var request = new OrderItemRequest
            {
                MediaId = Guid.NewGuid(),
                Quantity = 101
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Quantity)
                 .WithErrorMessage("Quantity cannot exceed 100 items per media");
        }

        [Theory]
        [InlineData(1)]
        [InlineData(50)]
        [InlineData(100)]
        public async Task Request_Valid_ShouldNotHaveError(int quantity)
        {
            // Arrange
            var request = new OrderItemRequest
            {
                MediaId = Guid.NewGuid(),
                Quantity = quantity
            };

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}