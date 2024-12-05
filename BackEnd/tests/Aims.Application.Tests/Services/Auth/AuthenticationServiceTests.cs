using Aims.Application.DTO.Auth;
using Aims.Application.Jwt;
using Aims.Application.Services.Auth;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Xunit;

namespace Aims.Application.Tests.Services.Auth
{
    public class AuthenticationServiceTests
    {
        private readonly Mock<IJwtBuilder> _jwtBuilder;
        private readonly Mock<IEncryptor> _encryptor;
        private readonly Mock<IValidator<LoginRequest>> _loginValidator;
        private readonly Mock<IValidator<RegisterRequest>> _registerValidator;
        private readonly AuthenticationService _service;

        public AuthenticationServiceTests()
        {
            _jwtBuilder = new Mock<IJwtBuilder>();
            _encryptor = new Mock<IEncryptor>();
            _loginValidator = new Mock<IValidator<LoginRequest>>();
            _registerValidator = new Mock<IValidator<RegisterRequest>>();

            _service = new AuthenticationService(
                _jwtBuilder.Object,
                _encryptor.Object,
                _loginValidator.Object,
                _registerValidator.Object
            );
        }

        [Fact]
        public async Task Login_ValidRequest_ReturnsToken()
        {
            // Arrange
            var request = new LoginRequest { Username = "test", Password = "test" };
            var token = "test-token";

            _loginValidator.Setup(x => x.ValidateAsync(request, default))
                .ReturnsAsync(new ValidationResult());

            _jwtBuilder.Setup(x => x.GetToken(It.IsAny<Guid>()))
                .Returns(token);

            // Act
            var result = await _service.Login(request);

            // Assert
            Assert.Equal(token, result);
        }

        [Fact]
        public async Task Login_InvalidRequest_ThrowsValidationException()
        {
            // Arrange
            var request = new LoginRequest();
            _loginValidator.Setup(x => x.ValidateAsync(request, default))
                .ReturnsAsync(new ValidationResult(new[] { new ValidationFailure("", "") }));

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(async () =>
                await _service.Login(request));
        }

        [Fact]
        public async Task Register_ValidRequest_ReturnsHash()
        {
            // Arrange
            var request = new RegisterRequest
            {
                Username = "test",
                Password = "test",
                ConfirmPassword = "test"
            };
            var salt = "test-salt";
            var hash = "test-hash";

            _registerValidator.Setup(x => x.ValidateAsync(request, default))
                .ReturnsAsync(new ValidationResult());

            _encryptor.Setup(x => x.GetSalt()).Returns(salt);
            _encryptor.Setup(x => x.GetHash(request.Password, salt)).Returns(hash);

            // Act
            var result = await _service.Register(request);

            // Assert
            Assert.Equal(hash, result);
        }
    }
}
