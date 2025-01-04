using Aims.Application.DTO.Auth;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Validators.Auth
{
    // Validator for the RegisterRequest class.
    // Ensures that input data for user registration meets the specified requirements.
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        // Validate Username: Ensure it is not empty, has a length of 6-50 characters,
        // and only contains valid characters (letters, numbers, dots, underscores, or hyphens).
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .Length(6, 50)
                .Matches("^[a-zA-Z0-9._-]+$");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password must not be empty")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters")
                .Matches("[A-Z]").WithMessage("Password must contain uppercase letter")
                .Matches("[0-9]").WithMessage("Password must contain number");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
