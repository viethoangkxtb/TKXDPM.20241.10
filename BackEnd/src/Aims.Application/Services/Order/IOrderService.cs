using Aims.Application.DTO.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Order
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> ListOrders(Guid? userId = null, string? sessionId = null);
        Task SendOrderConfirmationEmail(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems);
        Task SendPaymentSuccessEmail(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems);
        Task<bool> CancelOrder(Guid orderId, Guid? userId = null, string? sessionId = null);
        Task<OrderDto> CreateOrder(PlaceOrderRequest request, Guid? userId, string sessionId);
    }
}
