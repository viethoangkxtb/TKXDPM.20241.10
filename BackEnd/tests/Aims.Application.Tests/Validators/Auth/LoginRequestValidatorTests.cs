using Xunit;
using FluentValidation.TestHelper;
using Aims.Application.Validators.Auth;
using Aims.Application.DTO.Auth;

namespace Aims.Application.Tests.Validators.Auth
{
    public class LoginRequestValidatorTests
    {
        private readonly LoginRequestValidator _validator;

        public LoginRequestValidatorTests()
        {
            _validator = new LoginRequestValidator();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Username_WhenEmpty_ShouldHaveError(string username)
        {
            // Arrange
            var model = new LoginRequest(username, "password123");

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Username);
        }

        [Theory]
        [InlineData("aaa", "Username must be between 6 and 50 characters long")]  // Too short
        [InlineData("thisusernameiswaytoolongandshouldfailvalidationnnnnnnnnnnn", "Username must be between 6 and 50 characters long")]  // Too long
        public async Task Username_WhenInvalidLength_ShouldHaveError(string username, string expectedError)
        {
            // Arrange
            var model = new LoginRequest(username, "password123");

            // Act
            var result = await _validator.TestValidateAsync(model);

            // Debug info
            Console.WriteLine($"Username length: {username.Length}");
            Console.WriteLine($"Validation errors: {string.Join(", ", result.Errors.Select(e => e.ErrorMessage))}");

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Username)
                 .WithErrorMessage(expectedError);
        }

        [Fact]
        public void Username_WhenValid_ShouldNotHaveError()
        {
            // Arrange
            var model = new LoginRequest("validuser", "password123");

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.Username);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Password_WhenEmpty_ShouldHaveError(string password)
        {
            // Arrange
            var model = new LoginRequest("username", password);

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Theory]
        [InlineData("12345")] // Too short
        public void Password_WhenTooShort_ShouldHaveError(string password)
        {
            // Arrange
            var model = new LoginRequest("username", password);

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Password_WhenValid_ShouldNotHaveError()
        {
            // Arrange
            var model = new LoginRequest("username", "validpassword123");

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.Password);
        }
    }
}