using MadWin.Application.DTOs.CommissionRates;
using MadWin.Domain.Entities.CommissionRates;
using MadWin.Domain.Entities.CurtainComponents;

namespace MadWin.Application.Services
{
    public interface ICommissionRatesService
    {
        Task<IEnumerable<CommissionRateDto>> GetAllCommissionRateAsync();

        Task<bool> EditCommissionRateAsync(CommissionRate commissionRate);

        Task<CommissionRate> GetByIdAsync(int id);
    }
}
