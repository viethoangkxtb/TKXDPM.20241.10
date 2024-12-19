using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Order
{
    public record ShippingCalculationRequest(
        string Province,
        string District,
        bool IsRushShipping,
        List<OrderItemDto> Items
    );
}
