using MadWin.Domain.Entities.CommissionRates;
using MadWin.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadWin.Domain.Interfaces
{
    public interface IOrderWidthPartRepository: IGenericRepository<OrderWidthPart>
    {
        string GetStringAsync(int orderId);
    }
}
