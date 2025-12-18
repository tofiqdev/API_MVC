using Bll.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll.Validators
{
    public class CreateAttendeeValidator : AbstractValidator<CreateAttendeeDto>
    {
        public CreateAttendeeValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required")
                .MaximumLength(100).WithMessage("First name cannot exceed 100 characters");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required")
                .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(200).WithMessage("Email cannot exceed 200 characters");

            RuleFor(x => x.Phone)
                .Matches(@"^\+994\d{9}$").WithMessage("Phone must be in format +994XXXXXXXXX");

            RuleFor(x => x.EventId)
                .GreaterThan(0).WithMessage("Valid event ID is required");
        }
    }
}
