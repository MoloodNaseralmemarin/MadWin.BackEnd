using MadWin.Domain.DTOs.Fators;
using MadWin.Domain.DTOs.FilterParameters;
using MadWin.Domain.DTOs.Orders;
using MadWin.Domain.Entities.CurtainComponents;
using MadWin.Domain.Interfaces;


namespace MadWin.Application.Services
{
    public interface IFactorDetailService
    {
        Task<FactorSummaryForAdminDto> GetOpenFactorAsync(int userId, int factorId);

        Task SoftDeleteAsync(IEnumerable<int> factorDetailIds);

        Task<FactorForAdminViewModel> GetAllFactorAsync(FilterParameter filter, int pageId = 1);

        Task<FactorForAdminViewModel> GetAllFactorByUserIdAsync(int userId,FilterParameter filter, int pageId = 1);

        Task<IEnumerable<FactorDetailDto>> GetByFactorIdAsync(int factorId);




    }
}
