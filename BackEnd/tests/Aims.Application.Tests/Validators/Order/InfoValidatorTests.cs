using Xunit;
using Aims.Application.Validators.Order;

namespace Aims.Application.Tests.Validators.Order
{
    public class InfoValidatorTests
    {
        [Theory]
        [InlineData("123 Main St", true)]
        [InlineData("123/A Main Street", true)]
        [InlineData("", false)]
        [InlineData(null, false)]
        [InlineData("123 Main St @#$", false)]
        public void BeValidAddress_ValidatesCorrectly(string address, bool expectedResult)
        {
            // Act
            var result = InfoValidator.BeValidAddress(address);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Theory]
        [InlineData("0123456789", true)]  // Valid 10-digit number
        [InlineData("0987654321", true)]  // Valid 10-digit number
        [InlineData("1234567890", false)] // Invalid: doesn't start with 0
        [InlineData("012345678", false)]  // Invalid: too short
        [InlineData("01234567890", false)] // Invalid: too long
        [InlineData("", false)]           // Invalid: empty
        [InlineData("abc1234567", false)] // Invalid: contains letters
        [InlineData("0123.456.789", true)] // Valid: with dots
        [InlineData("0123-456-789", true)] // Valid: with hyphens
        [InlineData("0123/456/789", true)] // Valid: with slashes
        [InlineData("0123.456-789", false)] // Invalid: mixed separators
        public void BeValidPhoneNumber_ValidatesCorrectly(string phoneNumber, bool expectedResult)
        {
            // Act
            var result = InfoValidator.BeValidPhoneNumber(phoneNumber);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Theory]
        [InlineData("John Doe", true)]
        [InlineData("Mary Jane", true)]
        [InlineData("John123", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        [InlineData("John@Doe", false)]
        [InlineData("John Doe Jr.", false)]
        public void BeValidName_ValidatesCorrectly(string name, bool expectedResult)
        {
            // Act
            var result = InfoValidator.BeValidName(name);

            // Assert
            Assert.Equal(expectedResult, result);
        }
    }
}