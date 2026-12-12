using MadWin.Domain.DTOs.Orders;
using MadWin.Domain.Lookups.DeliveryMethods;

namespace MadWin.WebHost.ViewModels.Orders
{
    public class OrderSummaryViewModel
    {
        public IEnumerable<DeliveryMethodInfoLookup> DeliveryMethods { get; set; }

        public OrderSummaryForAdminViewModel OrderSummaryForAdmin{ get;set;}

    }


}
