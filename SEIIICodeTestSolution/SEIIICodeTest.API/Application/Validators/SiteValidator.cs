using FluentValidation;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Application.Validators
{
    public class SiteValidator : AbstractValidator<Site>
    {
        public SiteValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

            RuleFor(x => x.CbsaCode)
             .NotEmpty().WithMessage("CBSA Code is required.")
             .Length(5).WithMessage("CBSA Code must be exactly 5 characters long.");

            RuleFor(x => x.Notes)
                .NotEmpty().WithMessage("Notes are required.")
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }
}
