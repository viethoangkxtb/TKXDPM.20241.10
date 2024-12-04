using Aims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Interfaces
{
    public interface IPaymentTransactionRepository
    {
        Task<PaymentTransaction> GetByIdAsync(Guid id);
        Task<IEnumerable<PaymentTransaction>> GetByInvoiceIdAsync(Guid invoiceId);
        Task<IEnumerable<PaymentTransaction>> GetByStatusAsync(string status);
        Task AddAsync(PaymentTransaction transaction);
        Task UpdateAsync(PaymentTransaction transaction);
    }
}
