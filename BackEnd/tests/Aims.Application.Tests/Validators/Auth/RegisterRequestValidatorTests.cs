using Xunit;
using FluentValidation.TestHelper;
using Aims.Application.Validators.Auth;
using Aims.Application.DTO.Auth;

namespace Aims.Application.Tests.Validators.Auth
{
    public class RegisterRequestValidatorTests
    {
        private readonly RegisterRequestValidator _validator;

        public RegisterRequestValidatorTests()
        {
            _validator = new RegisterRequestValidator();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("ab")] // Too short
        [InlineData("user@name")] // Invalid characters
        public async Task Username_Invalid_ShouldHaveError(string username)
        {
            // Arrange
            var request = new RegisterRequest(
                username,
                "Password123",
                "Password123",
                "test@email.com",
                "Test User"
            );

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Username);
        }

        [Fact]
        public async Task Username_Valid_ShouldNotHaveError()
        {
            // Arrange
            var request = new RegisterRequest(
                "validuser",
                "Password123",
                "Password123",
                "test@email.com",
                "Test User"
            );

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.Username);
        }

        [Theory]
        [InlineData("", "Password must not be empty")]
        [InlineData("pass", "Password must be at least 6 characters")]
        [InlineData("password", "Password must contain uppercase letter")]
        [InlineData("PASSWORD", "Password must contain number")]
        public async Task Password_Invalid_ShouldHaveError(string password, string expectedError)
        {
            // Arrange
            var request = new RegisterRequest(
                "validuser",
                password,
                password,
                "test@email.com",
                "Test User"
            );

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Password)
                 .WithErrorMessage(expectedError);
        }

        [Fact]
        public async Task Password_Valid_ShouldNotHaveError()
        {
            // Arrange
            var request = new RegisterRequest(
                "validuser",
                "Password123",
                "Password123",
                "test@email.com",
                "Test User"
            );

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public async Task PasswordConfirmation_DoesNotMatch_ShouldHaveError()
        {
            // Arrange
            var request = new RegisterRequest(
                "validuser",
                "Password123",
                "DifferentPassword123",
                "test@email.com",
                "Test User"
            );

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.ConfirmPassword);
        }

        [Theory]
        [InlineData("")]
        [InlineData("notanemail")]
        [InlineData("@invalidemail.com")]
        public async Task Email_Invalid_ShouldHaveError(string email)
        {
            // Arrange
            var request = new RegisterRequest(
                "validuser",
                "Password123",
                "Password123",
                email,
                "Test User"
            );

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact]
        public async Task Email_Valid_ShouldNotHaveError()
        {
            // Arrange
            var request = new RegisterRequest(
                "validuser",
                "Password123",
                "Password123",
                "test@email.com",
                "Test User"
            );

            // Act
            var result = await _validator.TestValidateAsync(request);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.Email);
        }
    }
}
