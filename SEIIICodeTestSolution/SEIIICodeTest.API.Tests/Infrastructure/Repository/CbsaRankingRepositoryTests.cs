using AutoFixture;
using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Context;
using SEIIICodeTest.API.Infrastructure.Repository;

namespace SEIIICodeTest.API.Tests.Infrastructure.Repository
{
    public class CbsaRankingRepositoryTests
    {
        private readonly Fixture _fixture;
        private CbsaRankingRepository _sut;
        private readonly AppContextInMemory _context;
        public CbsaRankingRepositoryTests()
        {
            _fixture = new();
            _context = new();
            _sut = new(_context);
        }
        [Fact]
        public async Task AddAsync_WhenDuplicateCbsaCode_ThenThrowsInvalidOperationException()
        {
            // Arrange
            var existing = _fixture.Build<CbsaRanking>()
                                   .With(x => x.CbsaCode, "12345")
                                   .Create();
            
            _context.AddOrUpdateCbsaRanking(existing); // add directly to context to simulate existing

            _sut = new CbsaRankingRepository(_context);
            var duplicate = _fixture.Build<CbsaRanking>()
                                    .With(x => x.CbsaCode, "12345")
                                    .Create();

            // Act / Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.AddAsync(duplicate));
        }

        [Fact]
        public async Task AddAsync_WhenNewRanking_ThenAssignsIdAndAdds()
        {
            // Arrange
            _sut = new CbsaRankingRepository(_context);
            var toAdd = _fixture.Build<CbsaRanking>()
                                .Without(x => x.Id)
                                .With(x => x.CbsaCode, Guid.NewGuid().ToString("D").Substring(0, 5))
                                .Create();

            // Act
            var created = await _sut.AddAsync(toAdd);

            // Assert
            Assert.NotNull(created);
            Assert.NotEqual(Guid.Empty, created.Id);
            Assert.True(_context.TryGetCbsaRanking(created.Id, out var stored));
            Assert.Same(created, stored);
        }

        [Fact]
        public async Task GetByIdAsync_WhenExists_ThenReturnsRanking()
        {
            // Arrange
            var existing = _fixture.Create<CbsaRanking>();
            _context.AddOrUpdateCbsaRanking(existing);

            _sut = new CbsaRankingRepository(_context);

            // Act
            var actual = await _sut.GetByIdAsync(existing.Id);

            // Assert
            Assert.NotNull(actual);
            Assert.Equal(existing.Id, actual!.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WhenNotExists_ThenReturnsNull()
        {
            // Arrange
            _sut = new CbsaRankingRepository(_context);

            // Act
            var actual = await _sut.GetByIdAsync(Guid.NewGuid());

            // Assert
            Assert.Null(actual);
        }

        [Fact]
        public async Task UpdateAsync_WhenNull_ThenThrowsArgumentNullException()
        {
            // Arrange
            _sut = new CbsaRankingRepository(_context);

            // Act / Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.UpdateAsync(null!));
        }

        [Fact]
        public async Task UpdateAsync_WhenNotExists_ThenReturnsNull()
        {
            // Arrange
            _sut = new CbsaRankingRepository(_context);
            var input = _fixture.Create<CbsaRanking>();

            // Act
            var result = await _sut.UpdateAsync(input);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_WhenExists_ThenReplacesAndReturnsUpdated()
        {
            // Arrange
            var existing = _fixture.Create<CbsaRanking>();
            _context.AddOrUpdateCbsaRanking(existing);

            _sut = new CbsaRankingRepository(_context);

            var modified = new CbsaRanking
            {
                Id = existing.Id,
                CbsaCode = existing.CbsaCode,
                Name = "Updated Name",
                Rank = existing.Rank + 1,
                YoyChange = existing.YoyChange + 100,
                PercentChange = existing.PercentChange + 1.0
            };

            // Act
            var updated = await _sut.UpdateAsync(modified);

            // Assert
            Assert.NotNull(updated);
            Assert.Equal(modified.Name, updated!.Name);
            Assert.True(_context.TryGetCbsaRanking(existing.Id, out var stored));
            Assert.Equal("Updated Name", stored!.Name);
        }

        [Fact]
        public async Task DeleteAsync_WhenNotExists_ThenReturnsFalse()
        {
            // Arrange
            _sut = new CbsaRankingRepository(_context);

            // Act
            var result = await _sut.DeleteAsync(Guid.NewGuid());

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_WhenExists_ThenRemovesAndReturnsTrue()
        {
            // Arrange
            var existing = _fixture.Create<CbsaRanking>();
            _context.AddOrUpdateCbsaRanking(existing);

            _sut = new CbsaRankingRepository(_context);

            // Act
            var result = await _sut.DeleteAsync(existing.Id);

            // Assert
            Assert.True(result);
            Assert.False(_context.TryGetCbsaRanking(existing.Id, out _));
        }

        [Fact]
        public async Task GetTotalAndAverage_WhenNoItems_ThenReturnsZero()
        {
            // Arrange
            _sut = new CbsaRankingRepository(_context);

            // Act
            var total = await _sut.GetTotalYoyChangeAsync();
            var average = await _sut.GetAverageYoyChangeAsync();

            // Assert
            Assert.Equal(0L, total);
            Assert.Equal(0.0, average);
        }

        [Fact]
        public async Task GetTotalAndAverage_WhenItemsExist_ThenReturnsExpectedValues()
        {
            // Arrange
            var firstCbsaRanking = _fixture.Build<CbsaRanking>().With(x => x.YoyChange, 10).Create();
            var secondCbsaRanking= _fixture.Build<CbsaRanking>().With(x => x.YoyChange, 20).Create();
            _context.AddOrUpdateCbsaRanking(firstCbsaRanking);
            _context.AddOrUpdateCbsaRanking(secondCbsaRanking);

            _sut = new CbsaRankingRepository(_context);

            // Act
            var total = await _sut.GetTotalYoyChangeAsync();
            var average = await _sut.GetAverageYoyChangeAsync();

            // Assert
            Assert.Equal(30L, total);
            Assert.Equal(15.0, average);
        }
    }
}
