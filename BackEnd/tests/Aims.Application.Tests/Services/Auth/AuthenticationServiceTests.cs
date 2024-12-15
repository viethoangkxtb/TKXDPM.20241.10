using Aims.Application.Data;
using Aims.Application.DTO.Auth;
using Aims.Application.Jwt;
using Aims.Application.Services.Auth;
using Aims.Application.Settings;
using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
using Aims.Infrastructure.Data;
using EmailSubsystem.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Linq.Expressions;
using Xunit;

namespace Aims.Application.Tests.Services.Auth
{
    public class AuthenticationServiceTests : IDisposable
    {
        private readonly Mock<IEmailService> _emailService;
        private readonly Mock<IOptions<AppSettings>> _appSettings;
        private readonly ApplicationDbContext _context;
        private readonly Mock<IJwtBuilder> _jwtBuilder;
        private readonly Mock<IEncryptor> _encryptor;
        private readonly Mock<IValidator<LoginRequest>> _loginValidator;
        private readonly Mock<IValidator<RegisterRequest>> _registerValidator;
        private readonly Mock<ILogger<AuthenticationService>> _logger;
        private readonly AuthenticationService _service;

        public AuthenticationServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _emailService = new Mock<IEmailService>();
            _appSettings = new Mock<IOptions<AppSettings>>();
            _context = new ApplicationDbContext(options);
            _jwtBuilder = new Mock<IJwtBuilder>();
            _encryptor = new Mock<IEncryptor>();
            _loginValidator = new Mock<IValidator<LoginRequest>>();
            _registerValidator = new Mock<IValidator<RegisterRequest>>();
            _logger = new Mock<ILogger<AuthenticationService>>();

            _appSettings.Setup(x => x.Value).Returns(new AppSettings
            {
                AppUrl = "http://localhost:5000"
            });

            _service = new AuthenticationService(
                _emailService.Object,
                _appSettings.Object,
                _jwtBuilder.Object,
                _encryptor.Object,
                _context,
                _loginValidator.Object,
                _registerValidator.Object,
                _logger.Object
            );
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsLoginResponse()
        {
            // Arrange
            var request = new LoginRequest("testuser", "password123");
            var salt = "testsalt";
            var hashedPassword = "hashedpassword123";
            var userId = Guid.NewGuid();
            var user = new User("testuser", hashedPassword, salt, "test@email.com", "Test User", "Customer");

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            _loginValidator.Setup(x => x.ValidateAsync(request, default))
                .ReturnsAsync(new FluentValidation.Results.ValidationResult());
            _encryptor.Setup(x => x.GetHash(request.Password, salt))
                .Returns(hashedPassword);
            _jwtBuilder.Setup(x => x.GetToken(user.Id, user.Role))
                .Returns("testtoken");

            // Act
            var result = await _service.Login(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("testtoken", result.Token);
            Assert.Equal("testuser", result.User.Username);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ThrowsDomainException()
        {
            // Arrange
            var request = new LoginRequest("testuser", "wrongpassword");
            var salt = "testsalt";
            var hashedPassword = "hashedpassword123";
            var user = new User("testuser", hashedPassword, salt, "test@email.com", "Test User", "Customer");

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            _loginValidator.Setup(x => x.ValidateAsync(request, default))
                .ReturnsAsync(new FluentValidation.Results.ValidationResult());
            _encryptor.Setup(x => x.GetHash(request.Password, salt))
                .Returns("wronghashedpassword");

            // Act & Assert
            await Assert.ThrowsAsync<DomainException>(() => _service.Login(request));
        }

        [Fact]
        public async Task Register_Success_ReturnsRegisterResponse()
        {
            // Arrange
            var request = new RegisterRequest("newuser", "password123", "password123", "new@email.com", "New User");
            var salt = "newsalt";
            var hashedPassword = "newhashedpassword123";

            _registerValidator.Setup(x => x.ValidateAsync(request, default))
                .ReturnsAsync(new FluentValidation.Results.ValidationResult());
            _encryptor.Setup(x => x.GetSalt())
                .Returns(salt);
            _encryptor.Setup(x => x.GetHash(request.Password, salt))
                .Returns(hashedPassword);
            _jwtBuilder.Setup(x => x.GetToken(It.IsAny<Guid>(), "Customer"))
                .Returns("newtoken");

            // Act
            var result = await _service.Register(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("newtoken", result.Token);
            Assert.Equal("newuser", result.User.Username);
            Assert.Equal("new@email.com", result.User.Email);

            var savedUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == "newuser");
            Assert.NotNull(savedUser);
            Assert.Equal(hashedPassword, savedUser.Password);
            Assert.Equal(salt, savedUser.Salt);

            _emailService.Verify(x => x.SendTemplatedEmailAsync(
                request.Email!,
                "VerifyEmail",
                It.Is<object>(o => o.GetType().GetProperty("Name")!.GetValue(o)!.ToString() == request.Name)
             ), Times.Once);
        }

        [Fact]
        public async Task Register_DuplicateUsername_ThrowsDomainException()
        {
            // Arrange
            var existingUser = new User("existinguser", "hashedpass", "salt", "existing@email.com", "Existing User", "Customer");
            await _context.Users.AddAsync(existingUser);
            await _context.SaveChangesAsync();

            var request = new RegisterRequest("existinguser", "password123", "password123", "new@email.com", "New User");

            _registerValidator.Setup(x => x.ValidateAsync(request, default))
                .ReturnsAsync(new FluentValidation.Results.ValidationResult());

            // Act & Assert
            await Assert.ThrowsAsync<DomainException>(() => _service.Register(request));
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}