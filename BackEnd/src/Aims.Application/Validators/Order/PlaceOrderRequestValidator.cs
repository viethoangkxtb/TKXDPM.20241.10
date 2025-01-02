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
              .Must(info => info.ContainsKey("phoneNumber") && InfoValidator.BeValidPhoneNumber(info["phoneNumber"]))
              .WithMessage("Invalid phone number format")
              .Must(info => info.ContainsKey("username") && InfoValidator.BeValidName(info["username"]))
              .WithMessage("Invalid username format")
              .Must(info => info.ContainsKey("village") && !string.IsNullOrWhiteSpace(info["village"]))
              .WithMessage("Village is required")
              .Must(info => info.ContainsKey("district") && !string.IsNullOrWhiteSpace(info["district"]))
              .WithMessage("District is required")
              .Must(info => info.ContainsKey("province") && !string.IsNullOrWhiteSpace(info["province"]))
              .WithMessage("Province is required")
              .WithMessage("Valid email is required for guest checkout");

            RuleFor(x => $"{x.DeliveryInfo["village"]}{x.DeliveryInfo["province"]}{x.DeliveryInfo["district"]}")
                .Must(InfoValidator.BeValidAddress).WithMessage("Address can only contain letters, numbers, spaces, and slashes.")
                .Must(address => address.Length <= 100).WithMessage("Combined length of Province, District, and Village must not exceed 100 characters.");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("Order must contain at least one item")
                .Must(items => items.Count <= 100).WithMessage("Cannot order more than 100 different items");

            RuleForEach(x => x.Items)
                .SetValidator(new OrderItemRequestValidator());
        }
    }
}
