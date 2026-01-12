using FluentValidation;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Application.Validators
{
    public class CbsaRankingValidator : AbstractValidator<CbsaRanking>
    {
        public CbsaRankingValidator()
        {
            RuleFor(x => x.CbsaCode)
                .NotEmpty().WithMessage("CBSA Code is required.")
                .Length(5).WithMessage("CBSA Code must be exactly 5 characters long.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

            RuleFor(x => x.Rank)
                .GreaterThan(0).WithMessage("Rank must be a positive integer.");

            RuleFor(x => x.YoyChange)
                .GreaterThanOrEqualTo(0).WithMessage("Year-over-Year Change cannot be negative.");

            RuleFor(x => x.PercentChange)
                .InclusiveBetween(0, 100.0)
                .WithMessage("Percent Change must be between -100.0 and 100.0.");
        }
    }
}
