using InterbankSubsystem.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterbankSubsystem.Momo
{
    public class MomoGateway : IPaymentGateway
    {
        private readonly MomoConfig _config;
        private readonly ILogger<MomoGateway> _logger;

        public MomoGateway(IOptions<MomoConfig> config, ILogger<MomoGateway> logger)
        {
            _config = config.Value;
            _logger = logger;
        }

        public Task<PaymentLinkResponse> CreatePaymentLink(PaymentLinkRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<PaymentTransactionResponse> ProcessCallback(IDictionary<string, string> callbackData)
        {
            throw new NotImplementedException();
        }

        public bool ValidateCallback(IDictionary<string, string> callbackData, string secureHash)
        {
            throw new NotImplementedException();
        }
    }
}
