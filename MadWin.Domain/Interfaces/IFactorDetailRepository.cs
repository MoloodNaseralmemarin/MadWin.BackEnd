using MadWin.Domain.DTOs.Fators;
using MadWin.Domain.DTOs.FilterParameters;
using MadWin.Domain.DTOs.Orders;
using MadWin.Domain.Entities.Factors;

namespace MadWin.Domain.Interfaces
{
    public interface IFactorDetailRepository : IGenericRepository<FactorDetail>
    {
        Task<FactorDetail> AddFactorDetailAsync(int factorId, int count, int productId);
        Task<decimal> FactorSum(int factorId);
        Task<bool> IsExistFactorDetailAsync(int factorId);
        Task<FactorDetail> GetFactorByfactorIdAsync(int factorId);

        Task<List<FactorDetail>> GetAllFactorDetailByFactorIdAsync(int factorId);

        Task<FactorDetail?> GetFactorDetailByProductIdAsync(int factorId, int productId);

        decimal GetSubtotalByFactorId(int factorId);
        Task<FactorForAdminViewModel> GetAllFactorAsync(FilterParameter filter, int pageId = 1);
        Task<FactorForAdminViewModel> GetAllFactorByUserIdAsync(int userId, FilterParameter filter, int pageId = 1);
        Task<FactorSummaryForAdminDto> GetOpenFactorAsync(int userId, int factorId);

        Task<IEnumerable<FactorDetailDto>> GetByFactorIdAsync(int factorId);
    }
}
