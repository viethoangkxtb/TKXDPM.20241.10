using Aims.Api.Controllers;
using Aims.Application.DTO.Auth;
using Aims.Application.Services.Auth;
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
        public async Task Login_Success_ReturnsOkWithToken()
        {
            // Arrange
            var request = new LoginRequest();
            var token = "test-token";
            _authService.Setup(x => x.Login(request))
                .ReturnsAsync(token);

            // Act
            var result = await _controller.Login(request) as OkObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(token, result.Value);
        }

        [Fact]
        public async Task Login_ValidationFails_ReturnsBadRequest()
        {
            // Arrange
            var request = new LoginRequest();
            _authService.Setup(x => x.Login(request))
                .ThrowsAsync(new ValidationException("error"));

            // Act
            var result = await _controller.Login(request) as BadRequestObjectResult;

            // Assert  
            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
        }
    }
}
