using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterbankSubsystem
{
    public interface IPayment
    {
        Task<string> GeneratePaymentURL(int amount, string contents) ;
    }
}
