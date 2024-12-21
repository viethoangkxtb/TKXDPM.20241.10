using Aims.Api.Commons;
using Aims.Application.DTO.Admin;
using Aims.Application.DTO.Users;
using Aims.Application.Services.Admin;
using Aims.Domain.Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aims.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IAdminService adminService,
            ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var stats = await _adminService.GetDashboardStats();
                return Ok(new ApiResponse<DashboardStatsDto>
                {
                    Succeeded = true,
                    Data = stats
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                return BadRequest(new ApiResponse<DashboardStatsDto>
                {
                    Succeeded = false,
                    Message = "Error getting dashboard stats",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var users = await _adminService.GetAllUsers(page, pageSize);
                return Ok(new ApiResponse<List<UserDashDto>>
                {
                    Succeeded = true,
                    Data = users
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users");
                return BadRequest(new ApiResponse<List<UserDto>>
                {
                    Succeeded = false,
                    Message = "Error getting users",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            try
            {
                var user = await _adminService.GetUserById(id);
                return Ok(new ApiResponse<UserDashDto>
                {
                    Succeeded = true,
                    Data = user
                });
            }
            catch (DomainException ex)
            {
                return NotFound(new ApiResponse<UserDto>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("users/{id}/lock")]
        public async Task<IActionResult> LockUser(Guid id)
        {
            try
            {
                await _adminService.LockUser(id);
                return Ok(new ApiResponse<object>
                {
                    Succeeded = true,
                    Message = "User locked successfully"
                });
            }
            catch (DomainException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("users/{id}/unlock")]
        public async Task<IActionResult> UnlockUser(Guid id)
        {
            try
            {
                await _adminService.UnlockUser(id);
                return Ok(new ApiResponse<object>
                {
                    Succeeded = true,
                    Message = "User unlocked successfully"
                });
            }
            catch (DomainException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }
    
    }

}
