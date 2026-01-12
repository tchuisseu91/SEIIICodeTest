using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Context;
using SEIIICodeTest.API.Infrastructure.Repository.Contracts;

namespace SEIIICodeTest.API.Infrastructure.Repository
{
    public class CbsaRankingRepository(AppContextInMemory context) : ICbsaRankingRepository
    {
        private readonly AppContextInMemory _context = context ?? throw new ArgumentNullException(nameof(context));
        public Task<CbsaRanking> AddAsync(CbsaRanking cbsaRanking)
        {
            if (cbsaRanking is null)
            {
                throw new ArgumentNullException(nameof(cbsaRanking));
            }

            if (_context.CbsaRankings.Any(c => c.CbsaCode == cbsaRanking.CbsaCode))
            {
                throw new InvalidOperationException($"A CBSA Ranking with CbsaCode {cbsaRanking.CbsaCode} already exists.");
            }

            if (cbsaRanking.Id == Guid.Empty)
            {
                cbsaRanking.Id = Guid.NewGuid();
            }

            var added = _context.AddOrUpdateCbsaRanking(cbsaRanking);

            return Task.FromResult(added);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            if (!_context.TryGetCbsaRanking(id, out _))
            {
                return Task.FromResult(false);
            }

            var removed = _context.TryRemoveCbsaRanking(id, out _);

            return Task.FromResult(removed);
        }

        public Task<CbsaRanking?> GetByIdAsync(Guid id)
        {
            return _context.TryGetCbsaRanking(id, out var ranking)
                ? Task.FromResult(ranking)
                : Task.FromResult<CbsaRanking?>(null);
        }


        public Task<CbsaRanking?> UpdateAsync(CbsaRanking cbsaRanking)
        {
            if (cbsaRanking is null)
            {
                throw new ArgumentNullException(nameof(cbsaRanking));
            }

            if (!_context.TryGetCbsaRanking(cbsaRanking.Id, out var _))
            {
                return Task.FromResult<CbsaRanking?>(null);
            }

            // Replace the stored ranking with the provided one (ensures thread-safety via AddOrUpdate).
            var updated = _context.AddOrUpdateCbsaRanking(cbsaRanking);

            return Task.FromResult<CbsaRanking?>(updated);
        }

        public Task<long> GetTotalYoyChangeAsync()
        {
            if (_context.CbsaRankings.Count == 0)
            {
                return Task.FromResult(0L);
            }

            var sum = _context.CbsaRankings.Sum(x => x.YoyChange);

            return Task.FromResult(sum);
        }

        public Task<double> GetAverageYoyChangeAsync()
        {
            if (_context.CbsaRankings.Count == 0)
            {
                return Task.FromResult(0.0);
            }

            var average = _context.CbsaRankings.Average(x => x.YoyChange);

            return Task.FromResult(average);
        }
    }
}
