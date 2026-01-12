using FluentValidation;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Application.Validators
{
    public class ProjectValidator : AbstractValidator<Project>
    {
        public ProjectValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

           RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Start Date is required.")
                .InclusiveBetween(DateTime.MinValue, DateTime.MaxValue).WithMessage("Start Date must be a valid Date between Min and Max date values.");
        }
    }
}
