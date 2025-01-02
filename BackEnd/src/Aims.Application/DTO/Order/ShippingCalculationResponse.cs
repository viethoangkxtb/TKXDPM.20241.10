using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Order
{
    public record ShippingCalculationResponse(
        decimal ShippingFee,
        decimal TotalWeight,
        bool CanRushShip,
        decimal SubTotal,
        decimal VAT,  // VAT only on products
        decimal Total // SubTotal + VAT + ShippingFee
    );
}
