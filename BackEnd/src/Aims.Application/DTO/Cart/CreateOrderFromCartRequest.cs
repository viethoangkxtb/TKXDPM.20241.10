using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Cart
{
    public record CreateOrderFromCartRequest(
        Dictionary<string, string> DeliveryInfo,
        Guid[] SelectedMediaIds
    );
}
