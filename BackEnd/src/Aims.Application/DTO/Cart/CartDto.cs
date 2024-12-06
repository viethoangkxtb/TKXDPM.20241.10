using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Cart
{
    public record CartDto(
        Guid Id,
        List<CartItemDto> Items,
        decimal Total
    );

}
