
using Aims.Application.DTO.Auth;
using Aims.Application.Jwt;
using FluentValidation;

namespace Aims.Application.Services.Auth
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IJwtBuilder _jwtBuilder;
        private readonly IEncryptor _encryptor;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<RegisterRequest> _registerValidator;

        public AuthenticationService(
            IJwtBuilder jwtBuilder,
            IEncryptor encryptor,
            IValidator<LoginRequest> loginValidator,
            IValidator<RegisterRequest> registerValidator)
        {
            _jwtBuilder = jwtBuilder;
            _encryptor = encryptor;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
        }

        public async Task<string> Login(LoginRequest request)
        {
            var validation = await _loginValidator.ValidateAsync(request);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            return _jwtBuilder.GetToken(Guid.NewGuid());
        }

        public async Task<string> Register(RegisterRequest request)
        {
            var validation = await _registerValidator.ValidateAsync(request);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var salt = _encryptor.GetSalt();
            return _encryptor.GetHash(request.Password, salt);
        }


    }

}
