using MadWin.Domain.DTOs.Orders;

namespace MadWin.WebHost.ViewModels.Orders
{
    public class OrderSummaryForAdminViewModel
    {
        public OrderFilterParameters Filter { get; set; }
        public PagedResult<OrderSummaryForAdminViewModel> OrderSummary { get; set; }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
