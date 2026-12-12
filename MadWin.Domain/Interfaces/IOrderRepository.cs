using MadWin.Domain.DTOs.Orders;
using MadWin.Domain.Entities.CurtainComponents;
using MadWin.Domain.Entities.Orders;
using MadWin.Domain.Lookups.Orders;

namespace MadWin.Domain.Interfaces
{
    public interface IOrderRepository:IGenericRepository<Order>
    {
        Task<int> CreateOrderInitialAsync(Order order);

        Task UpdatePriceAndCommissionAsync(int orderId, decimal basePrice, int commissionFee, int commissionId);

        Task UpdatePriceAndDeliveryAsync(int deliveryId,int orderId);

        Task<Order> GetOrderByOrderIdAsync(int orderId);

        Task<OrderInfoLookup> GetOrderInfoByOrderIdAsync(int orderId);
        Task<int> CountOrders();

        Task SoftDeleteFromOrderAsync(IEnumerable<int> orderIds);

        Task<IEnumerable<CurtainComponentDetail>> GetByOrderIdAsync(int orderId);

        Task<OrderSummaryForAdminDto> GetTodayOrdersAsync(int userId);

        Task<OrderForAdminViewModel> GetAllOrdersAsync(OrderFilterParameters filter, int pageId = 1);

        Task<OrderForAdminViewModel> GetAllOrdersByUserIdAsync(int userId, OrderFilterParameters filter, int pageId = 1);
    }
}
