using MadWin.Domain.DTOs.Fators;
using MadWin.Domain.Entities.Factors;

namespace MadWin.Application.Services
{
    public interface IFactorService
    {
        Task<int> AddFactorAsync(int userId, int productId, int count);

        Task<Factor> GetFactorByFactorIdAsync(int factorId);

        Task UpdatePriceAndDeliveryAsync(int deliveryId, int factorId);
        Task UpdateIsFinalyFactorAsync(int factorId);

        Task<int> CreateOrGetOpenFactorAsync(int userId);
        Task AddOrUpdateFactorDetailAsync(int factorId, int productId, int count);
        Task UpdateFactorSumAsync(int factorId);
        decimal GetSubtotal(int factorId);

        Task<int> CountFactors();

        Task<FactorSummaryForSendSMS> GetFactorDetailForSendSMSAsync(int factorId);


        Task<FactorSummaryForAdminItemDto?> GetFactorSummaryByFactorIdAsync(int factorId);


    }
}


