using FluentValidation.TestHelper;
using SEIIICodeTest.API.Application.Validators;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Tests.Application.Validators
{
    public class UserValidatorTests
    {
        private readonly UserValidator _validator;
        public UserValidatorTests()
        {
            _validator = new();
        }
        [Fact]
        public void Validate_WhenUserIsValid_ThenIsValid()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "alex.taylor@example.com",
                DisplayName = "Alex Taylor",
                SelectedProjects = 
                {
                    new Project { ProjectId = Guid.NewGuid(), Name = "Project A", StartDate = DateTime.UtcNow }
                },
                SavedSites = 
                {
                    new Site { SiteId = Guid.NewGuid(), Name = "Site A", CbsaCode = "12345", Notes = "note" }
                }
            };

            // Act
            var result = _validator.TestValidate(user);

            // Assert
            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_WhenEmailInvalid_ThenHasEmailError()
        {
            // Arrange
            var user = new User { Id = Guid.NewGuid(), Email = "not-an-email", DisplayName = "Name" };

            // Act
            var result = _validator.TestValidate(user);

            // Assert
            result.ShouldHaveValidationErrorFor(u => u.Email);
        }
        [Fact]
        public void Validate_WhenDisplayNameTooLong_ThenHasDisplayNameError()
        {
            // Arrange
            var longName = new string('x', 101);
            var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", DisplayName = longName };

            // Act
            var result = _validator.TestValidate(user);

            // Assert
            result.ShouldHaveValidationErrorFor(u => u.DisplayName);
        }

        [Fact]
        public void Validate_WhenSelectedProjectsContainInvalidProject_ThenHasChildValidationError()
        {
            // Arrange
            var invalidProject = new Project
            {
                ProjectId = Guid.Empty, // ProjectValidator requires NotEmpty
                Name = string.Empty,    // Name required
                StartDate = default     // StartDate invalid (NotEmpty on DateTime)
            };
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "a@b.com",
                DisplayName = "Name",
                SelectedProjects = new List<Project> { invalidProject }
            };

            // Act
            var result = _validator.TestValidate(user);

            // Assert
            Assert.False(result.IsValid);
            Assert.True(result?.Errors.Any(e => e.PropertyName.StartsWith("SelectedProjects")));
        }

        [Fact]
        public void Validate_WhenSavedSitesContainInvalidSite_ThenHasChildValidationError()
        {
            // Arrange
            var invalidSite = new Site
            {
                SiteId = Guid.Empty, // SiteValidator requires NotEmpty
                Name = string.Empty, // Name required
                CbsaCode = "123",    // Length must be 5
                Notes = string.Empty // Notes required
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "a@b.com",
                DisplayName = "Name",
                SavedSites = { invalidSite }
            };

            // Act
            var result = _validator.TestValidate(user);

            // Assert
            Assert.False(result.IsValid);
            Assert.True(result?.Errors.Any(e => e.PropertyName.StartsWith("SavedSites")));
        }
    }
}
