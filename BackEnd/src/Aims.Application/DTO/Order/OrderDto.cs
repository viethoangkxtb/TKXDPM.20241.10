using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Order
{
    public record OrderDto(
        Guid Id,
        string Status,
        DateTime CreatedAt,
        decimal Total,
        List<OrderItemDto> Items
    );

}
