using MadWin.Domain.DTOs.Calculations;
using MadWin.Domain.DTOs.Orders;
using MadWin.Domain.Entities.CurtainComponents;
using MadWin.Domain.Entities.Orders;
using MadWin.Domain.Interfaces;
using System.Threading.Tasks;


namespace MadWin.Application.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<CurtainComponentProductGroupLookup>> GetCalculationAsync(int categoryId, int subCategoryId);
        Task<int> CreateOrderInitialAsync(CreateDto dto, int userId,decimal basePrice);

        Task UpdatePriceAndCommissionAsync(int orderId, decimal basePrice, int commissionFee, int commissionId);

        Task UpdatePriceAndDeliveryAsync(int deliveryId,int orderId);

        Task UpdateIsFinalyOrderAsync(int orderId);
        Task<Order> GetOrderByOrderIdAsync(int orderId);

        Task<int> CountOrders();

        Task<OrderSummaryForAdminDto> GetTodayOrdersAsync(int userId);

        Task<OrderForAdminViewModel> GetAllOrdersAsync(OrderFilterParameters filter, int pageId = 1);

        Task<OrderForAdminViewModel> GetAllOrdersByUserIdAsync(int userId, OrderFilterParameters filter, int pageId = 1);

        Task<IEnumerable<CurtainComponentDetail>> GetCurtainComponentDetailsByOrderIdAsync(int orderId);
        Task SoftDeleteFromOrderAsync(int[] orderId);

        Task<decimal> GetSumPriceWithFeeByOrder(int[] orderIds, int userId);
    }
}
