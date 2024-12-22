using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterbankSubsystem.Paypal
{
    public class PayPalConfig
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string PaymentEndpoint { get; set; } = string.Empty;
        public bool IsSandbox { get; set; } = true;
    }
}
