using Aims.Application.DTO.Order;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Validators.Order
{
    public class PlaceOrderRequestValidator : AbstractValidator<PlaceOrderRequest>
    {
        public PlaceOrderRequestValidator()
        {
            RuleFor(x => x.DeliveryInfo)
                .NotNull()
                .Must(info => info.ContainsKey("phoneNumber") && !string.IsNullOrWhiteSpace(info["phoneNumber"]))
                .WithMessage("Phone number is required")
                .Must(info => info.ContainsKey("username") && !string.IsNullOrWhiteSpace(info["username"]))
                .WithMessage("Username is required")
                .Must(info => info.ContainsKey("village") && !string.IsNullOrWhiteSpace(info["village"]))
                .WithMessage("Village is required")
                .Must(info => info.ContainsKey("district") && !string.IsNullOrWhiteSpace(info["district"]))
                .WithMessage("District is required")
                .Must(info => info.ContainsKey("province") && !string.IsNullOrWhiteSpace(info["province"]))
                .WithMessage("Province is required");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("Order must contain at least one item")
                .Must(items => items.Count <= 100).WithMessage("Cannot order more than 100 different items");

            RuleForEach(x => x.Items)
                .SetValidator(new OrderItemRequestValidator());
        }
    }
}
