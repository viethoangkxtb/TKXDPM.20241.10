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
            RuleFor(x => x.Village)
                .NotEmpty().WithMessage("Village is required");

            RuleFor(x => x.Province)
                .NotEmpty().WithMessage("Province is required");

            RuleFor(x => x.District)
                .NotEmpty().WithMessage("District is required");

            RuleFor(x => $"{x.Village}{x.Province}{x.District}")
                .Must(InfoValidator.BeValidAddress).WithMessage("Address can only contain letters, numbers, spaces, and slashes.")
                .Must(address => address.Length <= 100).WithMessage("Combined length of Province and District must not exceed 100 characters.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .Must(InfoValidator.BeValidName).WithMessage("Name can only contain letters and spaces.")
                .MaximumLength(30).WithMessage("Name cannot exceed 30 characters");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Must(InfoValidator.BeValidPhoneNumber).WithMessage("Invalid phone number format");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("Items list cannot be empty");

            RuleForEach(x => x.Items)
                .SetValidator(new OrderItemRequestValidator());
        }
   
    }
}
