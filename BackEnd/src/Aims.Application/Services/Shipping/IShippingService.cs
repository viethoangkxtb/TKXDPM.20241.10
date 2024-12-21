using Aims.Application.DTO.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Services.Shipping
{
    public interface IShippingService
    {
        Task<ShippingCalculationResponse> CalculateShippingFee(ShippingCalculationRequest request);
        //Task<Dictionary<string, decimal>> GetProvinceFees();
    }
}
