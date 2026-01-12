using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Infrastructure.Repository.Contracts
{
    public interface ICbsaRankingRepository
    {
        Task<CbsaRanking?> GetByIdAsync(Guid id); 
        Task<CbsaRanking> AddAsync(CbsaRanking cbsaRanking); 
        Task<CbsaRanking?> UpdateAsync(CbsaRanking cbsaRanking); 
        Task<bool> DeleteAsync(Guid id);
        Task<long> GetTotalYoyChangeAsync();
        Task<double> GetAverageYoyChangeAsync();

    }
}
