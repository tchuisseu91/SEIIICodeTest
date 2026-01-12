using AutoFixture;
using NSubstitute;
using SEIIICodeTest.API.Application.Services;
using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Repository.Contracts;

namespace SEIIICodeTest.API.Tests.Application.Services
{
    public class UserServiceTests
    {
        private readonly IUserRepository _userRepository;
        private IFixture _fixture;
        private readonly UserService _sut;

        public UserServiceTests()
        {
            _userRepository = Substitute.For<IUserRepository>();
            _fixture = new Fixture();
            _sut = new UserService(_userRepository);
        }

        [Fact]
        public async Task GetByIdAsync_WhenUserExists_ThenReturnsUser()
        {
            // Arrange
            var id = Guid.NewGuid();

            var expected = _fixture
                .Build<User>()
                .With(u => u.Id, id)
                .Create();

            _userRepository.GetByIdAsync(id).Returns(Task.FromResult<User?>(expected));

            //Act
            var actual = await _sut.GetByIdAsync(id);

            //Assert
            Assert.Same(expected, actual);
            await _userRepository.Received(1).GetByIdAsync(id);
        }

        [Fact]
        public async Task GetByIdAsync_WhenUserDoesNotExist_ThenReturnsNull()
        {
            // Arrange
            var id = Guid.NewGuid();
            _userRepository.GetByIdAsync(id).Returns(Task.FromResult<User?>(null));

            // Act
            var actual = await _sut.GetByIdAsync(id);

            // Assert
            Assert.Null(actual);
            await _userRepository.Received(1).GetByIdAsync(id);
        }

        [Fact]
        public async Task AddProjectAsync_WhenRepositoryAddsProjectSuccessfully_ThenReturnsTrue()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var project = _fixture.Create<Project>();
            _userRepository.AddProjectAsync(userId, project).Returns(Task.FromResult(true));

            // Act
            var result = await _sut.AddProjectAsync(userId, project);

            // Assert
            Assert.True(result);
            await _userRepository.Received(1).AddProjectAsync(userId, project);
        }


        [Fact]
        public async Task AddProjectAsync_WhenRepositoryFailsToAddProject_ThenReturnsFalse()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var project = _fixture.Create<Project>();
            _userRepository.AddProjectAsync(userId, project).Returns(Task.FromResult(false));

            // Act
            var result = await _sut.AddProjectAsync(userId, project);

            // Assert
            Assert.False(result);
            await _userRepository.Received(1).AddProjectAsync(userId, project);
        }

        [Fact]
        public async Task RemoveSiteAsyncWhen_RepositoryRemovesSiteSuccessfully_ThenReturnsTrue()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var siteId = Guid.NewGuid();
            _userRepository.RemoveSiteAsync(userId, siteId).Returns(Task.FromResult(true));

            // Act
            var result = await _sut.RemoveSiteAsync(userId, siteId);

            // Assert
            Assert.True(result);
            await _userRepository.Received(1).RemoveSiteAsync(userId, siteId);
        }

        [Fact]
        public async Task RemoveSiteAsync_WhenRepositoryFailsToRemoveSite_ThenReturnsFalse()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var siteId = Guid.NewGuid();
            _userRepository.RemoveSiteAsync(userId, siteId).Returns(Task.FromResult(false));

            // Act
            var result = await _sut.RemoveSiteAsync(userId, siteId);

            // Assert
            Assert.False(result);
            await _userRepository.Received(1).RemoveSiteAsync(userId, siteId);
        }

        [Fact]
        public async Task CreateAsync_When_CreatesUser_Then_ReturnsCreatedUser()
        {
            // Arrange
            var user = _fixture.Create<User>();
            var created = _fixture.Create<User>();
            _userRepository.CreateAsync(Arg.Any<User>()).Returns(Task.FromResult(created));

            // Act
            var result = await _sut.CreateAsync(user);

            // Assert
            Assert.Same(created, result);
            await _userRepository.Received(1).CreateAsync(user);
        }
    }
}
