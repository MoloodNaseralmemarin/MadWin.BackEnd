using MadWin.Application.DTOs.Discounts;
using MadWin.Domain.DTOs.DisCounts;
using MadWin.Domain.DTOs.Orders;
using MadWin.Domain.Entities.Discounts;
using MadWin.Domain.Entities.Users;
using MadWin.Domain.Interfaces;

namespace MadWin.Application.Services
{
    public interface IDiscountService
    {



      

        Task<DiscountResultDto> ApplyDiscountForOrderAsync(int orderId, string discountCode);

        Task<DiscountResultDto> ApplyDiscountForFactorAsync(int factorId, string discountCode);
        Task<DiscountUseType> UseDiscountForFactorAsync(int factorId, string code, int userId);
        Task<DiscountUseType> UseDiscountForOrderAsync(int orderId, string code, int userId);


        Task<Discount> GetByIdAsync(int id);
        Task<DiscountForAdminViewModel> GetAllDiscountsAsync(int pageId = 1);

        Task AddDiscount(Discount discount);

        Task<bool> IsExistDisCountCode(string discountCode);
    }
}
        