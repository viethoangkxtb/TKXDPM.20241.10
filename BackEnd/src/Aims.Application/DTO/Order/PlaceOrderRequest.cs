using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Order
{
    public record PlaceOrderRequest
    {
        public Dictionary<string, string> DeliveryInfo { get; init; } = new();
        public List<OrderItemRequest> Items { get; init; } = new();
    }
}
