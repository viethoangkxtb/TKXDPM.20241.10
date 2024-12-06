using Aims.Application.Data;
using Aims.Application.DTO.Auth;
using Aims.Application.Jwt;
using Aims.Application.Services.Auth;
using Aims.Domain.Entities;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using System.Linq.Expressions;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace Aims.Application.Tests.Services.Auth
{
    public class AuthenticationServiceTests
    {
        private readonly Mock<IJwtBuilder> _jwtBuilder;
        private readonly Mock<IEncryptor> _encryptor;
        private readonly Mock<IApplicationDbContext> _context;
        private readonly Mock<IValidator<LoginRequest>> _loginValidator;
        private readonly Mock<IValidator<RegisterRequest>> _registerValidator;
        private readonly AuthenticationService _service;

        public AuthenticationServiceTests()
        {
            _jwtBuilder = new Mock<IJwtBuilder>();
            _encryptor = new Mock<IEncryptor>();
            _context = new Mock<IApplicationDbContext>();
            _loginValidator = new Mock<IValidator<LoginRequest>>();
            _registerValidator = new Mock<IValidator<RegisterRequest>>();

            _service = new AuthenticationService(
                _jwtBuilder.Object,
                _encryptor.Object,
                _context.Object,
                _loginValidator.Object,
                _registerValidator.Object
            );
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsLoginResponse()
        {
            var request = new LoginRequest("test", "password");
            var user = new User("test", "hashedPassword", "salt", "test@email.com", "Test User", "Customer");
            var token = "token";

            _loginValidator.Setup(x => x.ValidateAsync(request, default)).ReturnsAsync(new ValidationResult());
            _context.Setup(x => x.Users.FirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), default)).ReturnsAsync(user);
            _encryptor.Setup(x => x.GetHash(request.Password, user.Salt)).Returns(user.Password);
            _jwtBuilder.Setup(x => x.GetToken(user.Id, user.Role)).Returns(token);

            var result = await _service.Login(request);

            Assert.Equal(token, result.Token);
            Assert.Equal(user.Id, result.User.Id);
        }

        [Fact]
        public async Task Register_Success_ReturnsRegisterResponse()
        {
            var request = new RegisterRequest("test", "password", "password", "test@email.com", "Test User");
            var token = "token";

            _registerValidator.Setup(x => x.ValidateAsync(request, default)).ReturnsAsync(new ValidationResult());
            _context.Setup(x => x.Users.AnyAsync(It.IsAny<Expression<Func<User, bool>>>(), default)).ReturnsAsync(false);
            _encryptor.Setup(x => x.GetSalt()).Returns("salt");
            _encryptor.Setup(x => x.GetHash(request.Password, "salt")).Returns("hashedPassword");
            _context.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

            var result = await _service.Register(request);

            Assert.Equal(token, result.Token);
            Assert.Equal(request.Username, result.User.Username);
        }
    }
}
