using Aims.Api.Commons;
using Aims.Api.Controllers;
using Aims.Application.DTO.Auth;
using Aims.Application.DTO.Users;
using Aims.Application.Services.Auth;
using Aims.Domain.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Aims.Api.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthenticationService> _authService;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authService = new Mock<IAuthenticationService>();
            _controller = new AuthController(_authService.Object);
        }

        [Fact]
        public async Task Login_Success_ReturnsOkWithResponse()
        {
            // Arrange
            var request = new LoginRequest("test", "password");
            var response = new LoginResponse("token", new UserDto(Guid.NewGuid(), "test", "test@email.com", "Test User", null, "Customer"));
            _authService.Setup(x => x.Login(request)).ReturnsAsync(response);

            // Act
            var result = await _controller.Login(request) as OkObjectResult;
            var apiResponse = result?.Value as ApiResponse<LoginResponse>;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.NotNull(apiResponse);
            Assert.True(apiResponse.Succeeded);
            Assert.Equal(response, apiResponse.Data);
        }

        [Fact]
        public async Task Login_ValidationFails_ReturnsBadRequest()
        {
            // Arrange
            var request = new LoginRequest("", "");
            var validationException = new ValidationException("Validation failed");
            _authService.Setup(x => x.Login(request)).ThrowsAsync(validationException);

            // Act
            var result = await _controller.Login(request) as BadRequestObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
        }

        [Fact]
        public async Task Login_DomainException_ReturnsBadRequest()
        {
            var request = new LoginRequest("test", "wrong");
            var domainException = new DomainException("Invalid credentials");
            _authService.Setup(x => x.Login(request)).ThrowsAsync(domainException);

            var result = await _controller.Login(request) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
            Assert.Contains("Invalid credentials", result.Value!.ToString());
        }

        [Fact]
        public async Task Register_Success_ReturnsOkWithResponse()
        {
            // Arrange
            var request = new RegisterRequest("test", "Pass123!", "Pass123!", "test@email.com", "Test User");
            var response = new RegisterResponse("token", new UserDto(Guid.NewGuid(), "test", "test@email.com", "Test User", null, "Customer"));
            _authService.Setup(x => x.Register(request)).ReturnsAsync(response);

            // Act
            var result = await _controller.Register(request) as OkObjectResult;
            var apiResponse = result?.Value as ApiResponse<RegisterResponse>;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.NotNull(apiResponse);
            Assert.True(apiResponse.Succeeded);
            Assert.Equal(response, apiResponse.Data);
        }

        [Fact]
        public async Task Register_ValidationFails_ReturnsBadRequest()
        {
            // Arrange
            var request = new RegisterRequest("", "", "", "", "");
            var validationException = new ValidationException("Validation failed");
            _authService.Setup(x => x.Register(request)).ThrowsAsync(validationException);

            // Act
            var result = await _controller.Register(request) as BadRequestObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
        }

        [Fact]
        public async Task Register_DomainException_ReturnsBadRequest()
        {
            var request = new RegisterRequest("existing", "Pass123!", "Pass123!", "test@email.com", "Test User");
            var domainException = new DomainException("Username already exists");
            _authService.Setup(x => x.Register(request)).ThrowsAsync(domainException);

            var result = await _controller.Register(request) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
            Assert.Contains("Username already exists", result.Value!.ToString());
        }

    }
}