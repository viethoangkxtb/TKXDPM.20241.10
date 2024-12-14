
using Aims.Application.Data;
using Aims.Application.DTO.Auth;
using Aims.Application.DTO.Users;
using Aims.Application.Jwt;
using Aims.Application.Settings;
using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
using EmailSubsystem.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Aims.Application.Services.Auth
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IEmailService _emailService;
        private readonly AppSettings _appSettings;
        private readonly IJwtBuilder _jwtBuilder;
        private readonly IEncryptor _encryptor;
        private readonly IApplicationDbContext _context;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(
            IEmailService emailService,
            IOptions<AppSettings> appSettings,
            IJwtBuilder jwtBuilder,
            IEncryptor encryptor,
            IApplicationDbContext context,
            IValidator<LoginRequest> loginValidator,
            IValidator<RegisterRequest> registerValidator,
            ILogger<AuthenticationService> logger
            )
        {
            _emailService = emailService;
            _appSettings = appSettings.Value;
            _jwtBuilder = jwtBuilder;
            _encryptor = encryptor;
            _context = context;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
            _logger = logger;
        }

        public async Task<LoginResponse> Login(LoginRequest request)
        {
            await _loginValidator.ValidateAndThrowAsync(request);
            _logger.LogInformation("Login attempt for user: {Username}", request.Username);
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username)
                ?? throw new DomainException("Invalid credentials");

            var hashedPassword = _encryptor.GetHash(request.Password, user.Salt);
            if (hashedPassword != user.Password)
                throw new DomainException("Invalid credentials");
            if (user.IsLocked)
                throw new DomainException($"{nameof(user)} is locked");
            var token = _jwtBuilder.GetToken(user.Id, user.Role);
            return new LoginResponse(
                token,
                new UserDto(user.Id, user.Username, user.Email, user.Name, user.Avatar, user.Role)
            );
        }

        public async Task<RegisterResponse> Register(RegisterRequest request)
        {
            await _registerValidator.ValidateAndThrowAsync(request);

            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                throw new DomainException("Username already exists");

            var salt = _encryptor.GetSalt();
            var hashedPassword = _encryptor.GetHash(request.Password, salt);

            var user = new User(
                request.Username,
                hashedPassword,
                salt,
                request.Email??"",
                request.Name,
                "Customer"
            );

            user.Lock();

            _context.Users.Add(user);
            await _context.SaveChangesAsync(CancellationToken.None);

            var token = _jwtBuilder.GetToken(user.Id, user.Role);
            var verificationLink = $"{_appSettings.AppUrl}/api/v1/auth/verify-email?token={token}";
            await _emailService.SendTemplatedEmailAsync(
                request.Email!,
                "VerifyEmail",
                new 
                {
                    Name = request.Name,
                    VerificationLink = verificationLink
                });
            return new RegisterResponse(
                token,
                new UserDto(user.Id, user.Username, user.Email, user.Name, user.Avatar, user.Role)
            );
        }

        public async Task VerifyEmail(string token )
        {
            var Id = Guid.Parse(_jwtBuilder.ValidateToken(token));
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == Id && u.IsLocked)
                ?? throw new DomainException("Invalid verification token or account already verify");

            user.Unlock();
            await _context.SaveChangesAsync(CancellationToken.None);

        }
    }

}
