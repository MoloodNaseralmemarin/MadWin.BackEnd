
using MadWin.Domain.DTOs.DisCounts;
using MadWin.Domain.Entities.Discounts;
using MadWin.Domain.Lookups.Discounts;

namespace MadWin.Domain.Interfaces
{
    public interface IDiscountRepository:IGenericRepository<Discount>
    {
        Task<DiscountInfoLookup> GetDisCountForOrderInfoAsync(string code);
        Task<DiscountInfoLookup> GetDisCountForFactorInfoAsync(string code);

        Task<DiscountInfoLookup> GetDiscountInfoByDiscountIdAsync(int discountId);

        Task<bool> HasUserUsedDiscountAsync(int userId, int discountId, int orderId);

        Task<bool> IsExistDisCountCode(string discountcode);
        Task<DiscountForAdminViewModel> GetAllDiscountsAsync(int pageId = 1);

        
    }
}
