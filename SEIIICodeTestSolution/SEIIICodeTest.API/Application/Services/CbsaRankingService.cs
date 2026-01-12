using SEIIICodeTest.API.Application.Services.Contracts;
using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Repository.Contracts;

namespace SEIIICodeTest.API.Application.Services
{
    public class CbsaRankingService(ICbsaRankingRepository cbsaRankingRepository) : ICbsaRankingService
    {
        private readonly ICbsaRankingRepository _cbsaRankingRepository = cbsaRankingRepository 
            ?? throw new ArgumentNullException(nameof(cbsaRankingRepository));

        public Task<CbsaRanking?> GetByIdAsync(Guid id) => _cbsaRankingRepository.GetByIdAsync(id); 
        public Task<CbsaRanking> CreateAsync(CbsaRanking cbsaRanking) => _cbsaRankingRepository.AddAsync(cbsaRanking); 
        public Task<CbsaRanking?> UpdateAsync(Guid id, CbsaRanking cbsaRanking) 
        { 
            cbsaRanking.Id = id; 
            
            return _cbsaRankingRepository.UpdateAsync(cbsaRanking); 
        }
        public Task<bool> DeleteAsync(Guid id) => _cbsaRankingRepository.DeleteAsync(id);
        public Task<long> GetTotalYoyChangeAsync() => _cbsaRankingRepository.GetTotalYoyChangeAsync();
        public Task<double> GetAverageYoyChangeAsync() => _cbsaRankingRepository.GetAverageYoyChangeAsync();
    }
}
