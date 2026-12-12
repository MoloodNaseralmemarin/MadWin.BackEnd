
using MadWin.Application.DTOs.Cart;
using MadWin.Application.Services;
using MadWin.Core.DTOs.Orders;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Shop2City.WebHost.Controllers
{
    public class FactorsController : Controller
    {
        private readonly IFactorDetailService _factorDetailService;
        private readonly IDeliveryMethodService _deliveryMethodService;
        private readonly IDiscountService _discountService;
        private readonly IFactorService _factorService;
        public FactorsController(IFactorDetailService factorDetailService, IDeliveryMethodService deliveryMethodService, IDiscountService discountService, IFactorService factorService)
        {
            _factorDetailService = factorDetailService;
            _deliveryMethodService = deliveryMethodService;
            _discountService = discountService;
            _factorService = factorService;
        }

        #region حذف آیتم از فاکتور
        [HttpPost]
        public async Task<IActionResult> RemoveItemsByFactorAsync(int factorId, int[] factorDetailIds)
        {
            if (factorDetailIds == null || !factorDetailIds.Any())
                return Json(new { success = false, message = "هیچ آیتمی انتخاب نشده است." });

            // 1️⃣ حذف نرم از دیتابیس
            await _factorDetailService.SoftDeleteAsync(factorDetailIds);

            // 2️⃣ دریافت سبد خرید از Session
            var cart = HttpContext.Session.GetJson<List<ShopCartitemDto>>("Cart");

            if (cart != null && cart.Any())
            {
                // حذف آیتم‌های انتخاب شده
                cart.RemoveAll(c => factorDetailIds.Contains((int)c.ProductId)); // مطمئن شوید نوع داده ProductId صحیح است

                // 3️⃣ بررسی بعد از حذف
                if (cart == null || !cart.Any())
                {
                    // اگر سبد خالی شد، کلید سشن را حذف کن
                    HttpContext.Session.Remove("Cart");
                }
                else
                {
                    // در غیر این صورت، Session را بروزرسانی کن
                    HttpContext.Session.SetJson("Cart", cart);
                }
            }

            // 4️⃣ بررسی وضعیت فاکتور بعد از حذف
            var remainingItems = await _factorService.GetFactorSummaryByFactorIdAsync(factorId);
            bool isEmpty = remainingItems == null || !remainingItems.FactorDetails.Any();

            // 5️⃣ بازگشت نتیجه
            return Json(new
            {
                success = true,
                isEmpty,
                remainingCount = remainingItems?.FactorDetails.Count ?? 0
            });
        }
        #endregion




        [HttpGet]
        public IActionResult GetSubtotalPrice(int factorId)
        {
            var subtotal = _factorService.GetSubtotal(factorId);
            return Json(new { price = subtotal.ToString("N0") });

        }
        #region کد تخفیف
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UseDiscountForFactorAsync(int factorId, string discountCode)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId))
                return Json(new { success = false, message = "کاربر نامعتبر" });


            if (string.IsNullOrEmpty(discountCode))
                return Json(new { success = false, message = "کد تخفیف وارد نشده است." });


            var result = await _discountService.UseDiscountForFactorAsync(factorId, discountCode, userId);


            switch (result)
            {
                case DiscountUseType.Success:

                    var applyDiscount = await _discountService.ApplyDiscountForFactorAsync(factorId, discountCode);
                    return Json(new
                    {
                        success = true,
                        discountAmount = applyDiscount.DiscountAmount,
                        message = "کد تخفیف با موفقیت اعمال شد"
                    });

                case DiscountUseType.ExpirationDate:
                    return Json(new { success = false, message = "مهلت استفاده از کد تخفیف به پایان رسیده است" });

                case DiscountUseType.NotFound:
                    return Json(new { success = false, message = "کد تخفیف یافت نشد" });

                case DiscountUseType.Finished:
                    return Json(new { success = false, message = "سقف استفاده از این کد تخفیف به پایان رسیده است" });

                case DiscountUseType.UserUsed:
                    return Json(new { success = false, message = "شما قبلاً از این کد تخفیف استفاده کرده‌اید" });

                default:
                    return Json(new { success = false, message = "خطای ناشناخته‌ای رخ داده است" });
            }
        }
        #endregion



    }
}

