using Aims.Api.Commons;
using Aims.Application.DTO.Payment;
using Aims.Application.Services.Payments;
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

        public PaymentController(
            IPaymentService paymentService,
            ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        [HttpPost("create-payment-url")]
        public async Task<IActionResult> CreatePaymentUrl([FromBody] CreatePaymentUrlRequest request)
        {
            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
                var paymentUrl = await _paymentService.CreatePaymentUrl(request.OrderId, ipAddress, "vnpay");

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
