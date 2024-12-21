using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterbankSubsystem.Interfaces
{
    public interface IPaymentGateway
    {
        Task<PaymentLinkResponse> CreatePaymentLink(PaymentLinkRequest request);
        Task<PaymentTransactionResponse> ProcessCallback(IDictionary<string, string> callbackData);
        bool ValidateCallback(IDictionary<string, string> callbackData, string secureHash);
    }
}
