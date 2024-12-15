using Aims.Application.DTO.Cart;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Validators.Cart
{
    public class CreateOrderFromCartRequestValidator : AbstractValidator<CreateOrderFromCartRequest>
    {
        public CreateOrderFromCartRequestValidator()
        {
            RuleFor(x => x.DeliveryInfo)
                .NotNull().WithMessage("Delivery information is required")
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

            RuleFor(x => x.SelectedMediaIds)
                .NotEmpty().WithMessage("Must select at least one item")
                .Must(ids => ids.Length <= 100).WithMessage("Cannot order more than 100 items at once");
        }
    }
}
