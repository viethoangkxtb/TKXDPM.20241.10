using Aims.Domain.Common.Exceptions;
using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class CreditCard : EntityBase
    {
        public string CardNumber { get; private set; }
        public DateTime ExpiryDate { get; private set; }
        public string OwnerName { get; private set; }
        public string Password { get; private set; }

        private CreditCard() { }

        public CreditCard(string cardNumber, DateTime expiryDate, string ownerName, string password)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                throw new DomainException("Card number is required");
            if (expiryDate < DateTime.UtcNow)
                throw new DomainException("Card has expired");
            if (string.IsNullOrWhiteSpace(ownerName))
                throw new DomainException("Owner name is required");
            if (string.IsNullOrWhiteSpace(password))
                throw new DomainException("Password is required");

            CardNumber = cardNumber;
            ExpiryDate = expiryDate;
            OwnerName = ownerName;
            Password = password;
        }
    }
}
