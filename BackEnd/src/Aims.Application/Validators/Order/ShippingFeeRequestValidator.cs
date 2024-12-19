using Aims.Application.DTO.Order;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Validators.Order
{
    public class ShippingFeeRequestValidator : AbstractValidator<ShippingFeeRequest>
    {
        public ShippingFeeRequestValidator()
        {
            RuleFor(x => x.Province)
                .NotEmpty().WithMessage("Province is required");

            RuleFor(x => x.District)
                .NotEmpty().WithMessage("District is required");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("Items list cannot be empty");

            RuleForEach(x => x.Items)
                .SetValidator(new OrderItemRequestValidator());
        }
    }
}
