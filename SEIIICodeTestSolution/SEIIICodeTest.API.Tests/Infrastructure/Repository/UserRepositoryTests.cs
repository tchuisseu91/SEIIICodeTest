using AutoFixture;
using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Context;
using SEIIICodeTest.API.Infrastructure.Repository;

namespace SEIIICodeTest.API.Tests.Infrastructure.Repository
{
    public class UserRepositoryTests
    {
        private readonly Fixture _fixture;
        private UserRepository _sut;
        private readonly AppContextInMemory _context;
        public UserRepositoryTests()
        {
            _fixture = new();
            _context = new();
            _sut = new(_context);
        }

        [Fact]
        public async Task GetByIdAsync_WhenUserExists_ThenReturnsUser()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "test@example.com",
                DisplayName = "Tester",
                SelectedProjects = [],
                SavedSites = []
            };
            _context.AddOrUpdateUser(user);

            // Act
            var result = await _sut.GetByIdAsync(user.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result!.Id);
            Assert.Equal(user.Email, result.Email);
        }

        [Fact]
        public async Task GetByIdAsync_WhenUserDoesNotExist_ThenReturnsNull()
        {
            // Arrange
            // Act
            var result = await _sut.GetByIdAsync(Guid.NewGuid());

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddProjectAsync_WhenUserNotFound_ThenReturnsFalse()
        {
            // Arrange
            var project = new Project { ProjectId = Guid.Empty, Name = "P", StartDate = DateTime.UtcNow };

            // Act
            var result = await _sut.AddProjectAsync(Guid.NewGuid(), project);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task AddProjectAsync_WhenProjectIdEmpty_ThenAssignsIdAndAddsReturnsTrue()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "u@example.com",
                DisplayName = "U",
                SelectedProjects = new List<Project>(),
                SavedSites = new List<Site>()
            };
            _context.AddOrUpdateUser(user);
            var project = new Project { ProjectId = Guid.Empty, Name = "New Project", StartDate = DateTime.UtcNow };

            // Act
            var added = await _sut.AddProjectAsync(user.Id, project);

            // Assert
            Assert.True(added);
            Assert.True(_context.TryGetUser(user.Id, out var updatedUser));
            Assert.NotNull(updatedUser);
            Assert.Single(updatedUser!.SelectedProjects);
            Assert.NotEqual(Guid.Empty, updatedUser.SelectedProjects[0].ProjectId);
            Assert.Equal(project.Name, updatedUser.SelectedProjects[0].Name);
        }

        [Fact]
        public async Task AddProjectAsync_When_ProjectHasId_PreservesIdAndAdds_ReturnsTrue()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "u2@example.com",
                DisplayName = "U2",
                SelectedProjects = new List<Project>(),
                SavedSites = new List<Site>()
            };
            _context.AddOrUpdateUser(user);
            var existingProjectId = Guid.NewGuid();
            var project = new Project { ProjectId = existingProjectId, Name = "Existing Id Project", StartDate = DateTime.UtcNow };

            // Act
            var added = await _sut.AddProjectAsync(user.Id, project);

            // Assert
            Assert.True(added);
            Assert.True(_context.TryGetUser(user.Id, out var updatedUser));
            Assert.Single(updatedUser!.SelectedProjects);
            Assert.Equal(existingProjectId, updatedUser.SelectedProjects[0].ProjectId);
            Assert.Equal(project.Name, updatedUser.SelectedProjects[0].Name);
        }

        [Fact]
        public async Task RemoveSiteAsync_WhenUserNotFound_ThenReturnsFalse()
        {
            // Arrange
            var repo = new UserRepository(_context);

            // Act
            var result = await repo.RemoveSiteAsync(Guid.NewGuid(), Guid.NewGuid());

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task RemoveSiteAsync_WhenSiteNotFound_ThenReturnsFalse()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "u3@example.com",
                DisplayName = "U3",
                SelectedProjects = [],
                SavedSites = []
            };
            _context.AddOrUpdateUser(user);

            // Act
            var result = await _sut.RemoveSiteAsync(user.Id, Guid.NewGuid());

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task RemoveSiteAsync_WhenSiteExists_ThenRemovesAndReturnsTrue()
        {
            // Arrange
            var siteId = Guid.NewGuid();
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "u4@example.com",
                DisplayName = "U4",
                SelectedProjects = new List<Project>(),
                SavedSites =
                {
                    new Site { SiteId = siteId, Name = "S1", CbsaCode = "12345", Notes = "n" }
                }
            };
            _context.AddOrUpdateUser(user);

            // Act
            var removed = await _sut.RemoveSiteAsync(user.Id, siteId);

            // Assert
            Assert.True(removed);
            Assert.True(_context.TryGetUser(user.Id, out var updatedUser));
            Assert.Empty(updatedUser!.SavedSites);
        }

        [Fact]
        public async Task CreateAsync_WhenCalled_ThenAssignsIdAndAddsUser()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.Empty,
                Email = "new@example.com",
                DisplayName = "New",
                SelectedProjects = new List<Project>(),
                SavedSites = new List<Site>()
            };

            // Act
            var created = await _sut.CreateAsync(user);

            // Assert
            Assert.NotNull(created);
            Assert.NotEqual(Guid.Empty, created.Id);
            Assert.True(_context.TryGetUser(created.Id, out var stored));
            Assert.Equal(created.Email, stored!.Email);
        }
    }
}
