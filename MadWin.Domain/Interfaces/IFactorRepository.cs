using MadWin.Domain.DTOs.Fators;
using MadWin.Domain.Entities.Factors;
using MadWin.Domain.Lookups.Factors;

namespace MadWin.Domain.Interfaces
{
    public interface IFactorRepository: IGenericRepository<Factor>
    {
        Task<Factor> AddFactorAsync(int userId);
        Task<bool> IsExistOpenFactorAsync(int userId, bool isFinaly);

        Task UpdateFactorSum(int factorId);
        Task<Factor> GetFactorByUserIdAsync(int userId);
        Task<Factor> GetFactorByFactorIdAsync(int factorId);
        Task<FactorInfoLookup> GetFactorInfoByFactorIdAsync(int factorId);

        Task UpdatePriceAndDeliveryAsync(int deliveryId, int factorId);

        Task<Factor?> GetOpenFactorByUserIdAsync(int userId);
        Task<FactorSummaryForSendSMS> GetFactorDteailForSendSMSAsync(int factorId);
        Task<int> CountFactors();


    }
}
