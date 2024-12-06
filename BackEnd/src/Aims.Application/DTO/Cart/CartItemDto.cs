using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Cart
{
    public record CartItemDto(
        Guid MediaId,
        string MediaName,
        int Quantity,
        decimal Price
    );
}
