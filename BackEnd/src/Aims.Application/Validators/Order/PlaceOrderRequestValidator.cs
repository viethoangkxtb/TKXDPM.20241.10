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
                .NotNull().WithMessage("Delivery info is required")
                .Must(info => info.ContainsKey("phoneNumber") && !string.IsNullOrWhiteSpace(info["phoneNumber"]))
                .WithMessage("Phone number is required")
                .When(x => x.DeliveryInfo != null)
                .Must(info => info.ContainsKey("username") && !string.IsNullOrWhiteSpace(info["username"]))
                .WithMessage("Username is required")
                .When(x => x.DeliveryInfo != null)
                .Must(info => info.ContainsKey("village") && !string.IsNullOrWhiteSpace(info["village"]))
                .WithMessage("Village is required")
                .When(x => x.DeliveryInfo != null)
                .Must(info => info.ContainsKey("district") && !string.IsNullOrWhiteSpace(info["district"]))
                .WithMessage("District is required")
                .When(x => x.DeliveryInfo != null)
                .Must(info => info.ContainsKey("province") && !string.IsNullOrWhiteSpace(info["province"]))
                .WithMessage("Province is required")
                .When(x => x.DeliveryInfo != null);

            RuleFor(x => x.DeliveryInfo)
                .Must(info => !info.ContainsKey("phoneNumber") ||
                             (info.ContainsKey("phoneNumber") && InfoValidator.BeValidPhoneNumber(info["phoneNumber"])))
                .WithMessage("Invalid phone number format")
                .When(x => x.DeliveryInfo != null)
                .Must(info => !info.ContainsKey("username") ||
                             (info.ContainsKey("username") && InfoValidator.BeValidName(info["username"])))
                .WithMessage("Invalid username format")
                .When(x => x.DeliveryInfo != null);

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("Order must contain at least one item")
                .Must(items => items.Count <= 100)
                .WithMessage("Cannot order more than 100 different items");

            RuleForEach(x => x.Items)
                .SetValidator(new OrderItemRequestValidator());
        }
    }
}
