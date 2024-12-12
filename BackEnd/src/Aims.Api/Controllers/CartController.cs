using Aims.Api.Commons;
using Aims.Application.DTO.Cart;
using Aims.Application.DTO.Order;
using Aims.Application.Services.Cart;
using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aims.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ILogger<CartController> _logger;

        public CartController(ICartService cartService, ILogger<CartController> logger)
        {
            _cartService = cartService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            try
            {
                var userId = Guid.Parse(User.Claims.First(c => c.Type == "userId").Value);
                var cart = await _cartService.GetCart(userId);
                return Ok(new ApiResponse<CartDto>
                {
                    Succeeded = true,
                    Data = cart
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart");
                return BadRequest(new ApiResponse<CartDto>
                {
                    Succeeded = false,
                    Message = "Error getting cart",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            try
            {
                var userId = Guid.Parse(User.Claims.First(c => c.Type == "userId").Value);
                await _cartService.AddToCart(userId, request.MediaId, request.Quantity);
                var cart = await _cartService.GetCart(userId);

                return Ok(new ApiResponse<CartDto>
                {
                    Succeeded = true,
                    Data = cart,
                    Message = "Item added to cart successfully"
                });
            }
            catch (DomainException ex)
            {
                return BadRequest(new ApiResponse<CartDto>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPut("items/{mediaId}")]
        public async Task<IActionResult> UpdateCartItemQuantity(Guid mediaId, [FromBody] UpdateCartItemRequest request)
        {
            try
            {
                var userId = Guid.Parse(User.Claims.First(c => c.Type == "userId").Value);
                await _cartService.UpdateCartItemQuantity(userId, mediaId, request.Quantity);
                var cart = await _cartService.GetCart(userId);

                return Ok(new ApiResponse<CartDto>
                {
                    Succeeded = true,
                    Data = cart,
                    Message = "Cart item updated successfully"
                });
            }
            catch (DomainException ex)
            {
                return BadRequest(new ApiResponse<CartDto>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpDelete("items/{mediaId}")]
        public async Task<IActionResult> RemoveFromCart(Guid mediaId)
        {
            try
            {
                var userId = Guid.Parse(User.Claims.First(c => c.Type == "userId").Value);
                await _cartService.RemoveFromCart(userId, mediaId);
                var cart = await _cartService.GetCart(userId);

                return Ok(new ApiResponse<CartDto>
                {
                    Succeeded = true,
                    Data = cart,
                    Message = "Item removed from cart successfully"
                });
            }
            catch (DomainException ex)
            {
                return BadRequest(new ApiResponse<CartDto>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var userId = Guid.Parse(User.Claims.First(c => c.Type == "userId").Value);
                await _cartService.ClearCart(userId);

                return Ok(new ApiResponse<object>
                {
                    Succeeded = true,
                    Message = "Cart cleared successfully"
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

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrderFromCart([FromBody] CreateOrderFromCartRequest request)
        {
            try
            {
                var userId = Guid.Parse(User.Claims.First(c => c.Type == "userId").Value);
                var order = await _cartService.CreateOrderFromCart(userId, request.DeliveryInfo, request.SelectedMediaIds);

                return Ok(new ApiResponse<OrderDto>
                {
                    Succeeded = true,
                    Data = order,
                    Message = "Order created successfully"
                });
            }
            catch (DomainException ex)
            {
                return BadRequest(new ApiResponse<OrderDto>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }
    }
}
