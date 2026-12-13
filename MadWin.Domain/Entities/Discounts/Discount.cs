using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Users;
using MadWin.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Discounts
{
    /// <summary>
    /// A discount code usable on custom orders, ready orders, or both.
    /// </summary>
    [Table("Discounts", Schema = "Factors")]
    public class Discount : BaseEntity
    {
        #region Properties

        /// <summary>نوع سفارشی که این کد روی آن اعمال می‌شود.</summary>
        [Display(Name = "نوع سفارش")]
        [Required]
        public DiscountTarget Target { get; set; }

        [Display(Name = "کد تخفیف")]
        [Required(ErrorMessage = "لطفاً کد تخفیف را وارد کنید.")]
        [MaxLength(100)]
        [Column("DiscountCode")]
        public string DiscountCode { get; set; }

        [Display(Name = "درصد کد تخفیف")]
        [Required]
        [Range(0, 100, ErrorMessage = "درصد تخفیف باید بین ۰ تا ۱۰۰ باشد.")]
        public int Percent { get; set; }

        [Display(Name = "تعداد اولیه")]
        public int? InitialCount { get; set; }

        [Display(Name = "تعداد قابل استفاده")]
        [Required]
        public int UsableCount { get; set; }

        [Display(Name = "تاریخ شروع")]
        [Required]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [Display(Name = "تاریخ پایان")]
        [Required]
        public DateTime ExpiryDate { get; set; } = DateTime.UtcNow;

        #endregion

        #region Relationships

        public virtual List<UserDiscountCode> UserDiscountCodes { get; set; } = new List<UserDiscountCode>();

        #endregion
    }
}
