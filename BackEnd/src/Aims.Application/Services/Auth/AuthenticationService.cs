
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
        // Dependencies injected through constructor
        private readonly IEmailService _emailService; // For sending emails
        private readonly IJwtBuilder _jwtBuilder; // For creating JWT tokens
        private readonly IEncryptor _encryptor; // For encrypting passwords
        private readonly IApplicationDbContext _context; // Database context for accessing user data
        private readonly IValidator<LoginRequest> _loginValidator; // Validator for login requests
        private readonly IValidator<RegisterRequest> _registerValidator; // Validator for registration requests
        private readonly ILogger<AuthenticationService> _logger; // Logger for logging authentication events

        // Constructor for Dependency Injection
        public AuthenticationService(
            IEmailService emailService,
            IJwtBuilder jwtBuilder,
            IEncryptor encryptor,
            IApplicationDbContext context,
            IValidator<LoginRequest> loginValidator,
            IValidator<RegisterRequest> registerValidator,
            ILogger<AuthenticationService> logger
            )
        {
            _emailService = emailService;
            _jwtBuilder = jwtBuilder;
            _encryptor = encryptor;
            _context = context;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
            _logger = logger;
        }

        // Handles the login process
        public async Task<LoginResponse> Login(LoginRequest request)
        {
            // Validate the login request input
            await _loginValidator.ValidateAndThrowAsync(request);

            // Log the login attempt
            _logger.LogInformation("Login attempt for user: {Username}", request.Username);
            
            // Fetch the user from the database
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username)
                ?? throw new DomainException("Invalid credentials"); // User not found, throw exception

            // Verify the password using hashed password and salt
            var hashedPassword = _encryptor.GetHash(request.Password, user.Salt); // Password mismatch, throw exception
            if (hashedPassword != user.Password)
                throw new DomainException("Invalid credentials");

            // Check if the user is locked
            if (user.IsLocked)
                throw new DomainException($"{nameof(user)} is locked");

            // Generate a JWT token for the authenticated user
            var token = _jwtBuilder.GetToken(user.Id, user.Role);

            // Return login response with user info and token
            return new LoginResponse(
                token,
                new UserDto(user.Id, user.Username, user.Email, user.Name, user.Avatar, user.Role)
            );
        }

        // Handles user registration
        public async Task<RegisterResponse> Register(RegisterRequest request)
        {

            // Validate the registration request input
            await _registerValidator.ValidateAndThrowAsync(request);

            // Check if the username already exists in the database
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                throw new DomainException("Username already exists");

            // Create a salt and hash the password
            var salt = _encryptor.GetSalt();
            var hashedPassword = _encryptor.GetHash(request.Password, salt);

            // Create a new user object
            var user = new User(
                request.Username,
                hashedPassword,
                salt,
                request.Email??"",
                request.Name,
                "Customer" // Default role is "Customer"
            );

            // Lock the user account until email verification
            user.Lock();

            // Add the new user to the database
            _context.Users.Add(user);
            await _context.SaveChangesAsync(CancellationToken.None);

            // Generate a JWT token for the newly created user
            var token = _jwtBuilder.GetToken(user.Id, user.Role);

            // Create email verification link
            var verificationLink = $"http://aims.maiminhhoang.id.vn/api/v1/auth/verify-email?token={token}";
            
            // Send email with the verification link to the user's email
            await _emailService.SendTemplatedEmailAsync(
                request.Email!,
                "VerifyEmail",
                new 
                {
                    Name = request.Name,
                    VerificationLink = verificationLink
                });

            // Return registration response with token and user info
            return new RegisterResponse(
                token,
                new UserDto(user.Id, user.Username, user.Email, user.Name, user.Avatar, user.Role)
            );
        }

        // Handles email verification process
        public async Task VerifyEmail(string token )
        {
            // Validate the token and extract the user ID from it
            var Id = Guid.Parse(_jwtBuilder.ValidateToken(token));

            // Fetch the user and ensure the account is locked
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == Id && u.IsLocked)
                ?? throw new DomainException("Invalid verification token or account already verify");

            // Unlock the user's account after email verification
            user.Unlock();

            // Save the changes to the database
            await _context.SaveChangesAsync(CancellationToken.None);

        }
    }

}
