using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Application.Services.Contracts
{
    public interface ICbsaRankingService
    {
        Task<CbsaRanking?> GetByIdAsync(Guid id);
        Task<CbsaRanking> CreateAsync(CbsaRanking cbsaRanking);
        Task<CbsaRanking?> UpdateAsync(Guid id, CbsaRanking cbsaRa);
        Task<bool> DeleteAsync(Guid id);
        Task<long> GetTotalYoyChangeAsync();
        Task<double> GetAverageYoyChangeAsync();
    }
}
