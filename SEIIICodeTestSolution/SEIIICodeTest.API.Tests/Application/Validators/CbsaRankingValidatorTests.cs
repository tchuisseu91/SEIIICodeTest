using FluentValidation.TestHelper;
using SEIIICodeTest.API.Application.Validators;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Tests.Application.Validators
{
    public class CbsaRankingValidatorTests
    {
        private readonly CbsaRankingValidator _validator;
        public CbsaRankingValidatorTests()
        {
            _validator = new();
        }
        [Fact]
        public void Validate_WhenCbsaRankingIsValid_ThenPassesValidation()
        {
            // Arrange
            var model = new CbsaRanking
            {
                Id = Guid.NewGuid(),
                CbsaCode = "12345",
                Name = "Valid Name",
                Rank = 1,
                YoyChange = 0,
                PercentChange = 50.0
            };

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_WhenCbsaCodeEmpty_ThenHasError()
        {
            // Arrange
            var model = new CbsaRanking { CbsaCode = string.Empty, Name = "N", Rank = 1, YoyChange = 0, PercentChange = 0.0 };

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.CbsaCode);
        }

        [Theory]
        [InlineData("123")]    // too short
        [InlineData("123456")] // too long
        public void Validate_WhenCbsaCodeWrongLength_ThenHasError(string cbsa)
        {
            // Arrange
            var model = new CbsaRanking { CbsaCode = cbsa, Name = "N", Rank = 1, YoyChange = 0, PercentChange = 0.0 };

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.CbsaCode);
        }

        [Fact]
        public void Validate_WhenNameEmpty_ThenHasError()
        {
            // Arrange
            var model = new CbsaRanking { CbsaCode = "12345", Name = string.Empty, Rank = 1, YoyChange = 0, PercentChange = 0.0 };

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Fact]
        public void Validate_WhenNameTooLong_ThenHasError()
        {
            // Arrange
            var longName = new string('a', 101);
            var model = new CbsaRanking { CbsaCode = "12345", Name = longName, Rank = 1, YoyChange = 0, PercentChange = 0.0 };

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Fact]
        public void Validate_WhenRankIsZeroOrNegative_ThenHasError()
        {
            // Arrange
            var modelZero = new CbsaRanking { CbsaCode = "12345", Name = "N", Rank = 0, YoyChange = 0, PercentChange = 0.0 };
            var modelNegative = new CbsaRanking { CbsaCode = "12345", Name = "N", Rank = -1, YoyChange = 0, PercentChange = 0.0 };

            // Act
            var resultZero = _validator.TestValidate(modelZero);
            var resultNegative = _validator.TestValidate(modelNegative);

            // Assert
            resultZero.ShouldHaveValidationErrorFor(x => x.Rank);
            resultNegative.ShouldHaveValidationErrorFor(x => x.Rank);
        }

        [Fact]
        public void Validate_WhenYoyChangeNegative_ThenHasError()
        {
            // Arrange
            var model = new CbsaRanking { CbsaCode = "12345", Name = "N", Rank = 1, YoyChange = -1, PercentChange = 0.0 };

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.YoyChange);
        }

        [Theory]
        [InlineData(-0.1)]   // below lower bound
        [InlineData(100.1)]  // above upper bound
        public void Validate_WhenPercentChangeOutOfRange_ThenHasError(double percent)
        {
            // Arrange
            var model = new CbsaRanking { CbsaCode = "12345", Name = "N", Rank = 1, YoyChange = 0, PercentChange = percent };

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PercentChange);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(100.0)]
        public void Validate_WhenPercentChangeOnBoundary_ThenPassesValidation(double percent)
        {
            // Arrange
            var model = new CbsaRanking { CbsaCode = "12345", Name = "N", Rank = 1, YoyChange = 0, PercentChange = percent };

            // Act
            var result = _validator.TestValidate(model);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.PercentChange);
        }
    }
}
