using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Order
{
    public record ShippingFeeRequest
    {
        public string Province { get; init; } = string.Empty;
        public string District { get; init; } = string.Empty;
        public bool IsRushShipping { get; init; }
        public List<OrderItemRequest> Items { get; init; } = new();
    }
}
