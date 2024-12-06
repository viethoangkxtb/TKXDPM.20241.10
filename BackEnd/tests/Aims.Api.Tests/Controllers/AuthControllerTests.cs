using Aims.Api.Controllers;
using Aims.Application.DTO.Auth;
using Aims.Application.DTO.User;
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
        public async Task Login_Success_ReturnsOkWithResponse()
        {
            var request = new LoginRequest("test", "password");
            var response = new LoginResponse("token", new UserDto(Guid.NewGuid(), "test", "test@email.com", "Test User", null, "Customer"));
            _authService.Setup(x => x.Login(request)).ReturnsAsync(response);

            var result = await _controller.Login(request) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(response, result.Value);
        }

        [Fact]
        public async Task Login_ValidationFails_ReturnsBadRequest()
        {
            var request = new LoginRequest("", "");
            _authService.Setup(x => x.Login(request)).ThrowsAsync(new ValidationException("error"));

            var result = await _controller.Login(request) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
        }
    }
}
