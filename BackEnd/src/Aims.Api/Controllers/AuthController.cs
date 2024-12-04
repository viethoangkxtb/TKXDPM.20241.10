using Aims.Api.Models.Auth;
using Aims.Infrastructure.Jwt;
using Microsoft.AspNetCore.Mvc;

namespace Aims.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController: ControllerBase
    {
        private readonly IJwtBuilder _jwtBuilder;
        private readonly IEncryptor _encryptor;

        // Constructor with all dependencies
        public AuthController(IJwtBuilder jwtBuilder, IEncryptor encryptor)
        {
            _jwtBuilder = jwtBuilder;
            _encryptor = encryptor;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var token = _jwtBuilder.GetToken(Guid.NewGuid());
            return Ok(token);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Password is required");
            }
            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest("Password and Confirm Password do not match");
            }
            var salt = _encryptor.GetSalt();
            var hash = _encryptor.GetHash(request.Password, salt);
            return Ok(hash);
        }
    }
}
