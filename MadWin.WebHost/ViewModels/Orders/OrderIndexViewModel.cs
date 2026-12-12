using MadWin.Domain.DTOs.Orders;

namespace MadWin.WebHost.ViewModels.Orders
{
    public class OrderIndexViewModel
    {
        public PagedResult<OrderSummaryForAdminDto> Orders { get; set; }
        public OrderFilterParameters Filter { get; set; }
    }
}
