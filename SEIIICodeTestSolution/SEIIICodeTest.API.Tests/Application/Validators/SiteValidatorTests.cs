using FluentValidation.TestHelper;
using SEIIICodeTest.API.Application.Validators;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Tests.Application.Validators
{
    public class SiteValidatorTests
    {
        private readonly SiteValidator _validator = new();
        public SiteValidatorTests()
        {
            _validator = new();
        }
        [Fact]
        public void Validate_WhenSiteIsValid_ThenPassesValidation()
        {
            // Arrange
            var site = new Site
            {
                SiteId = Guid.NewGuid(),
                Name = "Valid Site Name",
                CbsaCode = "12345",
                Notes = new string('x', 10)
            };

            // Act
            var result = _validator.TestValidate(site);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_WhenNameIsEmpty_ThenHasNameError()
        {
            // Arrange
            var site = new Site
            {
                SiteId = Guid.NewGuid(),
                Name = string.Empty,
                CbsaCode = "12345",
                Notes = "Notes"
            };

            // Act
            var result = _validator.TestValidate(site);

            // Assert
            result.ShouldHaveValidationErrorFor(s => s.Name);
        }

        [Fact]
        public void Validate_WhenNameTooLong_ThenHasNameError()
        {
            // Arrange
            var site = new Site
            {
                SiteId = Guid.NewGuid(),
                Name = new string('a', 101), // max is 100
                CbsaCode = "12345",
                Notes = "Notes"
            };

            // Act
            var result = _validator.TestValidate(site);

            // Assert
            result.ShouldHaveValidationErrorFor(s => s.Name);
        }

        [Fact]
        public void Validate_WhenCbsaCodeIsEmpty_ThenHasCbsaCodeError()
        {
            // Arrange
            var site = new Site
            {
                SiteId = Guid.NewGuid(),
                Name = "Name",
                CbsaCode = string.Empty,
                Notes = "Notes"
            };

            // Act
            var result = _validator.TestValidate(site);

            // Assert
            result.ShouldHaveValidationErrorFor(s => s.CbsaCode);
        }

        [Theory]
        [InlineData("123")]    // too short
        [InlineData("123456")] // too long
        public void Validate_WhenCbsaCodeWrongLength_ThenHasCbsaCodeError(string cbsa)
        {
            // Arrange
            var site = new Site
            {
                SiteId = Guid.NewGuid(),
                Name = "Name",
                CbsaCode = cbsa,
                Notes = "Notes"
            };

            // Act
            var result = _validator.TestValidate(site);

            // Assert
            result.ShouldHaveValidationErrorFor(s => s.CbsaCode);
        }

        [Fact]
        public void Validate_WhenNotesIsEmpty_ThenHasNotesError()
        {
            // Arrange
            var site = new Site
            {
                SiteId = Guid.NewGuid(),
                Name = "Name",
                CbsaCode = "12345",
                Notes = string.Empty
            };

            // Act
            var result = _validator.TestValidate(site);

            // Assert
            result.ShouldHaveValidationErrorFor(s => s.Notes);
        }

        [Fact]
        public void Validate_WhenNotesTooLong_ThenHasNotesError()
        {
            // Arrange
            var site = new Site
            {
                SiteId = Guid.NewGuid(),
                Name = "Name",
                CbsaCode = "12345",
                Notes = new string('x', 501) // max is 500
            };

            // Act
            var result = _validator.TestValidate(site);

            // Assert
            result.ShouldHaveValidationErrorFor(s => s.Notes);
        }
    }
}
