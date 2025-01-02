using Aims.Api.Commons;
using Aims.Application.Data;
using Aims.Application.DTO.Order;
using Aims.Application.Services.Media;
using Aims.Application.Services.Order;
using Aims.Application.Services.Shipping;
using Aims.Domain.Common.Exceptions;
using Aims.Domain.Entities;
using Azure.Core;
using EmailSubsystem.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aims.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class PlaceOrderController : ControllerBase
    {
        private readonly IApplicationDbContext _context;
        private readonly IMediaService _mediaService;
        private readonly IShippingService _shippingService;
        private readonly ILogger<PlaceOrderController> _logger;
        private readonly IValidator<PlaceOrderRequest> _orderValidator;
        private readonly IValidator<ShippingFeeRequest> _shippingValidator;
        private readonly IOrderService _orderService;


        public PlaceOrderController(
            IApplicationDbContext context,
            IMediaService mediaService,
            IShippingService shippingService,
            ILogger<PlaceOrderController> logger,
            IValidator<PlaceOrderRequest> orderValidator,
            IValidator<ShippingFeeRequest> shippingValidator,
            IOrderService orderService
            )
        {
            _context = context;
            _mediaService = mediaService;
            _shippingService = shippingService;
            _logger = logger;
            _orderValidator = orderValidator;
            _shippingValidator = shippingValidator;
            _orderService = orderService;
        }

        [HttpPost("calculate-shipping")]
        public async Task<IActionResult> CalculateShipping([FromBody] ShippingFeeRequest request)
        {
            try
            {
                await _shippingValidator.ValidateAndThrowAsync(request);

                // Get media items to calculate subtotal
                var mediaIds = request.Items.Select(i => i.MediaId).ToList();
                var mediaItems = await _mediaService.GetMediaByIds(mediaIds);

                // Calculate subtotal
                decimal subtotal = 0;
                foreach (var item in request.Items)
                {
                    var media = mediaItems.FirstOrDefault(m => m.Id == item.MediaId)
                        ?? throw new DomainException($"Media {item.MediaId} not found");
                    subtotal += media.Price * item.Quantity;
                }

                // Calculate shipping fee
                var shippingCalc = await _shippingService.CalculateShippingFee(new ShippingCalculationRequest(
                    Province: request.Province,
                    District: request.District,
                    IsRushShipping: request.IsRushShipping,
                    Items: request.Items.Select(i =>
                        new OrderItemDto(
                            i.MediaId,
                            mediaItems.First(mediaItems => mediaItems.Id == i.MediaId).ImageUrl,
                            mediaItems.First(m => m.Id == i.MediaId).Name,
                            i.Quantity,
                            mediaItems.First(m => m.Id == i.MediaId).Price
                        )).ToList()
                ));

                var response = new ShippingFeeResponse
                {
                    ShippingFee = shippingCalc.ShippingFee,
                    TotalWeight = shippingCalc.TotalWeight,
                    CanRushShip = shippingCalc.CanRushShip,
                    SubTotal = subtotal,
                    VAT = shippingCalc.VAT,
                    Total = subtotal + shippingCalc.ShippingFee + shippingCalc.VAT
                };

                return Ok(new ApiResponse<ShippingFeeResponse>
                {
                    Succeeded = true,
                    Data = response
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new ApiResponse<ShippingFeeResponse>
                {
                    Succeeded = false,
                    Message = "Validation failed",
                    Errors = ex.Errors.Select(e => e.ErrorMessage).ToList()
                });
            }
            catch (DomainException ex)
            {
                return BadRequest(new ApiResponse<ShippingFeeResponse>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating shipping fee");
                return StatusCode(500, new ApiResponse<ShippingFeeResponse>
                {
                    Succeeded = false,
                    Message = "An error occurred while calculating shipping fee"
                });
            }
        }

        [HttpGet("cancel")]
        [AllowAnonymous]
        public async Task<IActionResult> CancelOrder(
         [FromQuery] Guid orderId,
         [FromQuery] Guid? userId = null,
         [FromQuery] string? sessionId = null)
        {
            try
            {
                // If user is authenticated via token, use that userId instead
                if (User.Identity?.IsAuthenticated == true)
                {
                    userId = Guid.Parse(User.Claims.First(c => c.Type == "userId").Value);
                }

                // If neither userId nor sessionId is provided in query params, try to get sessionId from header
                if (!userId.HasValue && string.IsNullOrEmpty(sessionId))
                {
                    sessionId = Request.Headers["X-Session-Id"].ToString();
                }

                await _orderService.CancelOrder(orderId, userId, sessionId);

                // Redirect to frontend success page
                return Redirect($"https://tkxdpm-btl.vercel.app/orders/{orderId}?cancelled=true");
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Failed to cancel order {OrderId}", orderId);
                return Redirect($"https://tkxdpm-btl.vercel.app/error?message={Uri.EscapeDataString(ex.Message)}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling order {OrderId}", orderId);
                return Redirect($"https://tkxdpm-btl.vercel.app/error?message=An unexpected error occurred");
            }
        }

        [HttpPost("standard")]
        public async Task<IActionResult> PlaceStandardOrder([FromBody] PlaceOrderRequest request)
        {
            try
            {
                await _orderValidator.ValidateAndThrowAsync(request);

                var userId = User.Identity?.IsAuthenticated == true
                    ? Guid.Parse(User.Claims.First(c => c.Type == "userId").Value)
                    : (Guid?)null;

                var sessionId = Request.Headers["X-Session-Id"].ToString();

                if (!userId.HasValue && string.IsNullOrEmpty(sessionId))
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Succeeded = false,
                        Message = "Either authentication or session ID is required"
                    });
                }

                // Ensure isRushShipping is false for standard orders
                request.DeliveryInfo["isRushShipping"] = "false";

                var order = await _orderService.CreateOrder(request, userId, sessionId);

                return Ok(new ApiResponse<OrderDto>
                {
                    Succeeded = true,
                    Data = order,
                    Message = "Order placed successfully"
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new ApiResponse<OrderDto>
                {
                    Succeeded = false,
                    Message = "Validation failed",
                    Errors = ex.Errors.Select(e => e.ErrorMessage).ToList()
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing standard order");
                return StatusCode(500, new ApiResponse<OrderDto>
                {
                    Succeeded = false,
                    Message = "An error occurred while placing the order"
                });
            }
        }

        [HttpPost("rush")]
        public async Task<IActionResult> PlaceRushOrder([FromBody] PlaceOrderRequest request)
        {
            try
            {
                await _orderValidator.ValidateAndThrowAsync(request);

                var userId = User.Identity?.IsAuthenticated == true
                    ? Guid.Parse(User.Claims.First(c => c.Type == "userId").Value)
                    : (Guid?)null;

                var sessionId = Request.Headers["X-Session-Id"].ToString();

                if (!userId.HasValue && string.IsNullOrEmpty(sessionId))
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Succeeded = false,
                        Message = "Either authentication or session ID is required"
                    });
                }

                // Ensure isRushShipping is true for rush orders
                request.DeliveryInfo["isRushShipping"] = "true";

                // First check if rush shipping is possible
                var shippingCalc = await _shippingService.CalculateShippingFee(new ShippingCalculationRequest(
                    Province: request.DeliveryInfo["province"],
                    District: request.DeliveryInfo["district"],
                    IsRushShipping: true,
                    Items: request.Items.Select(i => new OrderItemDto(i.MediaId,"", "", i.Quantity, 0)).ToList()
                ));

                if (!shippingCalc.CanRushShip)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Succeeded = false,
                        Message = "Rush shipping is not available for the selected items"
                    });
                }

                var order = await _orderService.CreateOrder(request, userId, sessionId);

                return Ok(new ApiResponse<OrderDto>
                {
                    Succeeded = true,
                    Data = order,
                    Message = "Rush order placed successfully"
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new ApiResponse<OrderDto>
                {
                    Succeeded = false,
                    Message = "Validation failed",
                    Errors = ex.Errors.Select(e => e.ErrorMessage).ToList()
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing rush order");
                return StatusCode(500, new ApiResponse<OrderDto>
                {
                    Succeeded = false,
                    Message = "An error occurred while placing the order"
                });
            }
        }

 
    }
}
