using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterbankSubsystem.Interfaces
{
    public record PaymentTransactionResponse(
       string OrderId,
       string TransactionId,
       string PaymentId,
       decimal Amount,
       PaymentStatus Status,
       DateTime ProcessedTime,
       string Message
   );
}
