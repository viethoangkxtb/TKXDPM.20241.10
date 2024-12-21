using Aims.Api.Commons;
using Aims.Application.DTO.Auth;
using Aims.Application.Services.Auth;
using Aims.Domain.Common.Exceptions;
using Azure;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aims.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class AuthController: ControllerBase
    {
        private readonly IAuthenticationService _authService;
        public AuthController(IAuthenticationService authService) 
        {
            _authService = authService; 
        }
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var token = await _authService.Login(request);
                return Ok(new ApiResponse<LoginResponse>
                {
                    Succeeded = true,
                    Data = token
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var response = await _authService.Register(request);
                return Ok(new ApiResponse<RegisterResponse>
                {
                    Succeeded = true,
                    Data = response
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("verify-email")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token)
        {
            try
            {
                await _authService.VerifyEmail(token);
                return Redirect("https://tkxdpm-btl.vercel.app/login?verified=true");
                //return Ok(new ApiResponse<object>
                //{
                //    Succeeded = true,
                //    Message = "Email verified successfully. You can now log in to your account."
                //});
            }
            catch (DomainException ex)
            {
                return Redirect($"https://tkxdpm-btl.vercel.app/error?message={Uri.EscapeDataString(ex.Message)}");
                //return BadRequest(new ApiResponse<object>
                //{
                //    Succeeded = false,
                //    Message = ex.Message
                //});
            }
        }
    }
}
