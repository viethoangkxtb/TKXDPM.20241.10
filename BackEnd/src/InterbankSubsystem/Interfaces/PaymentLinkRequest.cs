using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterbankSubsystem.Interfaces
{
    public record PaymentLinkRequest(
         string OrderId,
         decimal Amount,
         string Description,
         string ReturnUrl,
         string IpAddress
     );

}
