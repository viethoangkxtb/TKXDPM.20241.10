using Aims.Api.Commons;
using Aims.Application.DTO.Media;
using Aims.Application.Services.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aims.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class MediaController : ControllerBase
    {
        private readonly IMediaService _mediaService;
        private readonly ILogger<MediaController> _logger;

        public MediaController(IMediaService mediaService, ILogger<MediaController> logger)
        {
            _mediaService = mediaService;
            _logger = logger;
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchMedia([FromQuery] MediaSearchRequest request)
        {
            try
            {
                var result = await _mediaService.SearchMedia(request);
                return Ok(new ApiResponse<MediaSearchResponse>
                {
                    Succeeded = true,
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching media");
                return BadRequest(new ApiResponse<MediaSearchResponse>
                {
                    Succeeded = false,
                    Message = "Error searching media",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMediaById(Guid id)
        {
            try
            {
                var media = await _mediaService.GetMediaById(id);
                if (media == null)
                    return NotFound(new ApiResponse<MediaDto>
                    {
                        Succeeded = false,
                        Message = "Media not found"
                    });

                return Ok(new ApiResponse<MediaDto>
                {
                    Succeeded = true,
                    Data = media
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting media with id {Id}", id);
                return BadRequest(new ApiResponse<MediaDto>
                {
                    Succeeded = false,
                    Message = "Error getting media",
                    Errors = new List<string> { ex.Message }
                });
            }
        }
    }
}
