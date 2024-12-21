using Aims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Payments
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentUrl(Guid orderId, string ipAddress, string provider);
        Task<PaymentTransaction> ProcessPaymentCallback(IDictionary<string, string> callbackData);
    }
}
