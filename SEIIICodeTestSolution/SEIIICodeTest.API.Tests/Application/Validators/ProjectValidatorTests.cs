using FluentValidation.TestHelper;
using SEIIICodeTest.API.Application.Validators;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Tests.Application.Validators
{
    public class ProjectValidatorTests
    {
        private readonly ProjectValidator _validator;
        public ProjectValidatorTests()
        {
            _validator = new();
        }
        [Fact]
        public void Validate_WhenProjectIsValid_ThenPassesValidation()
        {
            // Arrange
            var project = new Project
            {
                ProjectId = Guid.NewGuid(),
                Name = "Valid Project",
                StartDate = DateTime.UtcNow
            };

            // Act
            var result = _validator.TestValidate(project);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_WhenNameIsEmpty_ThenHasNameError()
        {
            // Arrange
            var project = new Project
            {
                ProjectId = Guid.NewGuid(),
                Name = string.Empty,
                StartDate = DateTime.UtcNow
            };

            // Act
            var result = _validator.TestValidate(project);

            // Assert
            result.ShouldHaveValidationErrorFor(p => p.Name);
        }

        [Fact]
        public void Validate_WhenNameTooLong_ThenHasNameError()
        {
            // Arrange
            var project = new Project
            {
                ProjectId = Guid.NewGuid(),
                Name = new string('a', 101), // exceeds 100 chars
                StartDate = DateTime.UtcNow
            };

            // Act
            var result = _validator.TestValidate(project);

            // Assert
            result.ShouldHaveValidationErrorFor(p => p.Name);
        }

        [Fact]
        public void Validate_WhenStartDateIsDefault_ThenHasStartDateError()
        {
            // Arrange
            var project = new Project
            {
                ProjectId = Guid.NewGuid(),
                Name = "Project with default date",
                StartDate = default // DateTime.MinValue should be treated as empty by validator
            };

            // Act
            var result = _validator.TestValidate(project);

            // Assert
            result.ShouldHaveValidationErrorFor(p => p.StartDate);
        }
    }
}
