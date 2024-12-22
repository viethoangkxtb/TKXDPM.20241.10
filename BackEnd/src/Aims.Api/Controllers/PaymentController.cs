using Aims.Api.Commons;
using Aims.Application.DTO.Order;
using Aims.Application.DTO.Payment;
using Aims.Application.Services.Order;
using Aims.Application.Services.Payments;
using Aims.Domain.Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aims.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;
        private readonly IOrderService _orderService;
        public PaymentController(
            IPaymentService paymentService,
            IOrderService orderService,
            ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _orderService = orderService;
            _logger = logger;
        }
        private (Guid? userId, string? sessionId) GetUserIdentification()
        {
            var userId = User.Identity?.IsAuthenticated == true
                ? Guid.Parse(User.Claims.First(c => c.Type == "userId").Value)
                : (Guid?)null;

            var sessionId = Request.Headers["X-Session-Id"].ToString();

            if (!userId.HasValue && string.IsNullOrEmpty(sessionId))
            {
                throw new DomainException("Either authentication or session ID is required");
            }

            return (userId, sessionId);
        }
        [HttpGet("orders")]
        public async Task<IActionResult> ListOrders()
        {
            var (userId, sessionId) = GetUserIdentification();
            try
            {
                var orders = await _orderService.ListOrders(userId, sessionId);

                return Ok(new ApiResponse<IEnumerable<OrderDto>>
                {
                    Succeeded = true,
                    Data = orders,
                    Message = "Orders retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing orders");
                return BadRequest(new ApiResponse<IEnumerable<OrderDto>>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("create-payment-url")]
        public async Task<IActionResult> CreatePaymentUrl([FromBody] CreatePaymentUrlRequest request, [FromQuery] string? gateway)
        {
            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
                var paymentUrl = await _paymentService.CreatePaymentUrl(request.OrderId, ipAddress, gateway?.Length>0?gateway:"vnpay");

                return Ok(new ApiResponse<string>
                {
                    Succeeded = true,
                    Data = paymentUrl,
                    Message = "Payment URL created successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment URL");
                return BadRequest(new ApiResponse<string>
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("callback")]
        [AllowAnonymous]
        public async Task<IActionResult> PaymentCallback([FromQuery] Dictionary<string, string> callbackData)
        {
            try
            {

                var transaction = await _paymentService.ProcessPaymentCallback(callbackData);


                // Redirect to frontend with status
                return Redirect($"https://tkxdpm-btl.vercel.app/payment/status?orderId={transaction.InvoiceId}&status={transaction.Status}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment callback");
                return Redirect($"https://tkxdpm-btl.vercel.app/payment/error");
            }
        }
    }

}
