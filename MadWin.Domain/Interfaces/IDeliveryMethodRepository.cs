using MadWin.Domain.Entities.DeliveryMethods;
using MadWin.Domain.Lookups.CommissionRates;
using MadWin.Domain.Lookups.DeliveryMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadWin.Domain.Interfaces
{
    public interface IDeliveryMethodRepository:IGenericRepository<DeliveryMethod>
    {
        Task<IEnumerable<DeliveryMethodInfoLookup>> GetDeliveryMethodInfoAsync();

        Task<decimal> GetDeliveryMethodCostByIdAsync(int deliveryId);

        Task<DeliveryMethodInfoLookup> GetDeliveryMethodInfoAsync(int deliveryId);

    }
}
