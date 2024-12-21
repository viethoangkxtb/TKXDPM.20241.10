using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Order
{
    public record OrderItemDto(
        Guid MediaId,
        string ImageUrl,
        string MediaName,
        int Quantity,
        decimal Price
    );
}
