using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class PaymentTransaction : EntityBase
    {
        public Guid InvoiceId { get; private set; }
        //public Guid? CreditCardId { get; private set; }
        public string Status { get; private set; } = "Pending";
        public Invoice Invoice { get; private set; }
        //public CreditCard? CreditCard { get; private set; }

        public PaymentTransaction() { }
        public PaymentTransaction(Invoice invoice) { 
            InvoiceId = invoice.Id;
            Invoice = invoice;
            Status = "Pending";
        }

        //public PaymentTransaction(Invoice invoice, CreditCard creditCard)
        //{
        //    InvoiceId = invoice.Id;
        //    Invoice = invoice;
        //    CreditCardId = creditCard.Id;
        //    CreditCard = creditCard;
        //    Status = "Pending";
        //}

        public void UpdateStatus(string status)
        {
            Status = status;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
