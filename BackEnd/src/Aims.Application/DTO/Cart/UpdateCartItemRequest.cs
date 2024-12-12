using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Cart
{
    public record UpdateCartItemRequest(
        int Quantity
    );
}
