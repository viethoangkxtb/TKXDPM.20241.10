using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class Invoice : EntityBase
    {
        public Guid OrderId { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Order Order { get; private set; }
        public PaymentTransaction PaymentTransaction { get; private set; }

        private Invoice()
        {
            PaymentTransaction = new PaymentTransaction();
        }

        public Invoice(Order order, decimal amount)
        {
            OrderId = order.Id;
            Order = order;
            Amount = amount;
            CreatedAt = DateTime.UtcNow;
            PaymentTransaction = new PaymentTransaction();
        }

        public void AddPaymentTransaction(PaymentTransaction transaction)
        {
            PaymentTransaction= transaction;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
