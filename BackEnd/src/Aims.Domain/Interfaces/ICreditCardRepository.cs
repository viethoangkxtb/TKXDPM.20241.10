using Aims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Interfaces
{
    public interface ICreditCardRepository
    {
        Task<CreditCard> GetByIdAsync(Guid id);
        Task<CreditCard> GetByCardNumberAsync(string cardNumber);
        Task AddAsync(CreditCard creditCard);
        Task UpdateAsync(CreditCard creditCard);
        Task DeleteAsync(Guid id);
    }
}
