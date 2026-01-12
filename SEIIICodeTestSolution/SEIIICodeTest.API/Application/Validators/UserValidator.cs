using FluentValidation;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Application.Validators
{
    public class UserValidator : AbstractValidator<User>
    {
        public UserValidator() 
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(x => x.DisplayName)
                .NotEmpty().WithMessage("Display Name is required.")
                .MaximumLength(100).WithMessage("Display Name cannot exceed 100 characters.");

            RuleFor(x => x.SelectedProjects)
                .NotNull().WithMessage("SelectedProjects must be provided.");

            RuleForEach(x => x.SelectedProjects)
                .SetValidator(new ProjectValidator());

            RuleFor(x => x.SavedSites)
                .NotNull().WithMessage("SavedSites must be provided.");

            RuleForEach(x => x.SavedSites)
                .SetValidator(new SiteValidator());
        }
    }
}
