using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterbankSubsystem
{
    public class VnPaySubsystem : IPayment
    {
        public async Task<string> GeneratePaymentURL(int amount, string contents)
        {
            return await Task.FromResult("https://sandbox.vnpayment.vn/paymentv2/vpcpay.html");
        }
    }
}
