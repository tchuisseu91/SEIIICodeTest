using AutoFixture;
using NSubstitute;
using SEIIICodeTest.API.Application.Services;
using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Repository.Contracts;

namespace SEIIICodeTest.API.Tests.Application.Services
{
    public class CbsaRankingServiceTests
    {
        private readonly IFixture _fixture;
        private readonly ICbsaRankingRepository _cbsaRankingRepository;
        private readonly CbsaRankingService _sut;

        public CbsaRankingServiceTests()
        {
            _fixture = new Fixture();
            _cbsaRankingRepository = Substitute.For<ICbsaRankingRepository>();
            _sut = new CbsaRankingService(_cbsaRankingRepository);
        }

        [Fact]
        public async Task GetByIdAsync_WhenFound_ThenReturnsCbsaRanking()
        {
            // Arrange
            var expected = _fixture.Create<CbsaRanking>();
            _cbsaRankingRepository.GetByIdAsync(expected.Id).Returns(Task.FromResult<CbsaRanking?>(expected));

            // Act
            var actual = await _sut.GetByIdAsync(expected.Id);

            // Assert
            Assert.Same(expected, actual);
            await _cbsaRankingRepository.Received(1).GetByIdAsync(expected.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WhenNotFound_ThenReturnsNull()
        {
            // Arrange
            var id = Guid.NewGuid();
            _cbsaRankingRepository.GetByIdAsync(id).Returns(Task.FromResult<CbsaRanking?>(null));
            
            // Act
            var actual = await _sut.GetByIdAsync(id);

            // Assert
            Assert.Null(actual);
            await _cbsaRankingRepository.Received(1).GetByIdAsync(id);
        }

        [Fact]
        public async Task CreateAsync_WhenCalled_ThenForwardsToRepositoryAndReturnsCreated()
        {
            // Arrange
            
            var toCreate = _fixture
                .Build<CbsaRanking>()
                .Without(x => x.Id)
                .Create();

            var created = _fixture.Create<CbsaRanking>();
            _cbsaRankingRepository.AddAsync(Arg.Is<CbsaRanking>(c => c == toCreate)).Returns(Task.FromResult(created));

            // Act
            var result = await _sut.CreateAsync(toCreate);

            // Assert
            Assert.Same(created, result);
            await _cbsaRankingRepository.Received(1).AddAsync(toCreate);
        }

        [Fact]
        public async Task UpdateAsync_WhenExists_ThenSetsIdAndReturnsUpdated()
        {
            // Arrange
            var id = Guid.NewGuid();
            var input = _fixture.Create<CbsaRanking>();
            var updated = _fixture.Create<CbsaRanking>();

            _cbsaRankingRepository.UpdateAsync(Arg.Is<CbsaRanking>(c => c.Id == id)).Returns(Task.FromResult<CbsaRanking?>(updated));

            // Act
            var result = await _sut.UpdateAsync(id, input);

            // Assert
            Assert.Same(updated, result);
            await _cbsaRankingRepository.Received(1).UpdateAsync(Arg.Is<CbsaRanking>(c => c.Id == id));
        }

        [Fact]
        public async Task UpdateAsync_WhenNotExists_ThenReturnsNull()
        {
            // Arrange
            var id = Guid.NewGuid();
            var input = _fixture.Create<CbsaRanking>();
            _cbsaRankingRepository.UpdateAsync(Arg.Is<CbsaRanking>(c => c.Id == id)).Returns(Task.FromResult<CbsaRanking?>(null));
            
            // Act
            var result = await _sut.UpdateAsync(id, input);

            // Assert
            Assert.Null(result);
            await _cbsaRankingRepository.Received(1).UpdateAsync(Arg.Is<CbsaRanking>(c => c.Id == id));
        }

        [Fact]
        public async Task DeleteAsync_WhenExists_ThenReturnsTrue()
        {
            // Arrange
            var id = Guid.NewGuid();
            _cbsaRankingRepository.DeleteAsync(id).Returns(Task.FromResult(true));
            
            // Act
            var result = await _sut.DeleteAsync(id);

            // Assert
            Assert.True(result);
            await _cbsaRankingRepository.Received(1).DeleteAsync(id);
        }

        [Fact]
        public async Task DeleteAsync_When_NotExists_Then_ReturnsFalse()
        {
            // Arrange
            var id = Guid.NewGuid();
            _cbsaRankingRepository.DeleteAsync(id).Returns(Task.FromResult(false));
            
            // Act
            var result = await _sut.DeleteAsync(id);

            // Assert
            Assert.False(result);
            await _cbsaRankingRepository.Received(1).DeleteAsync(id);
        }

        [Fact]
        public async Task GetTotalYoyChangeAsync_WhenCalled_ThenReturnsSum()
        {
            // Arrange
            long expectedSum = 10;
            _cbsaRankingRepository.GetTotalYoyChangeAsync().Returns(Task.FromResult(expectedSum));
            
            // Act
            var result = await _sut.GetTotalYoyChangeAsync();

            // Assert
            Assert.Equal(expectedSum, result);
            await _cbsaRankingRepository.Received(1).GetTotalYoyChangeAsync();
        }

        [Fact]
        public async Task GetAverageYoyChangeAsync_When_Called_Then_ReturnsAverage()
        {
            // Arrange
            var expectedAverage = 6.5;
            _cbsaRankingRepository.GetAverageYoyChangeAsync().Returns(Task.FromResult(expectedAverage));
            
            // Act
            var result = await _sut.GetAverageYoyChangeAsync();

            // Assert
            Assert.Equal(expectedAverage, result);
            await _cbsaRankingRepository.Received(1).GetAverageYoyChangeAsync();
        }
    }
}
