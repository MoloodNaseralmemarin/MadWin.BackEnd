using MadWin.Domain.Entities.CommissionRates;
using MadWin.Domain.Lookups.CommissionRates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadWin.Domain.Interfaces
{
    public interface ICommissionRateRepository:IGenericRepository<CommissionRate>
    {
        Task<CommissionInfoLookup> GetCommissionInfoAsync(int partCount, bool isEqualParts);
    }
}
