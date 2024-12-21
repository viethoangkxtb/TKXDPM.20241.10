using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Order
{
    public record OrderItemRequest
    {
        public Guid MediaId { get; init; }
        public int Quantity { get; init; }
    }
}
