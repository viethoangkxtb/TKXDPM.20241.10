using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterbankSubsystem.Interfaces
{
    public record PaymentLinkResponse(
        string PaymentUrl,
        string TransactionId,
        string Message,
        PaymentStatus Status
    );
}
