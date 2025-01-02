using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.DTO.Order
{
    public record ShippingFeeResponse
    {
        public decimal ShippingFee { get; init; }
        public decimal TotalWeight { get; init; }
        public bool CanRushShip { get; init; }
        public decimal SubTotal { get; init; }
        public decimal VAT { get; init; }
        public decimal Total { get; init; }

    }
}
