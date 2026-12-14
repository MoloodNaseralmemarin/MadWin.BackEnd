using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.CommissionRates;
using MadWin.Domain.Entities.DeliveryMethods;
using MadWin.Domain.Entities.Discounts;
using MadWin.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MadWin.Domain.Entities.Products;

namespace MadWin.Domain.Entities.Orders
{
    /// <summary>
    /// A custom-made curtain order (made-to-measure), built from
    /// <see cref="CurtainComponentDetail"/> price lines.
    /// </summary>
    [Table("Orders", Schema = "Orders")]
    public class Order : BaseEntity
    {
        #region Properties

        [Display(Name = "کاربر")]
        public Guid UserId { get; set; }

        [Display(Name = "دسته اصلی")]
        public Guid CategoryId { get; set; }

        /// <summary>دسته فرعی (اختیاری).</summary>
        [Display(Name = "دسته فرعی")]
        public Guid? SubCategoryId { get; set; }

        [Display(Name = "عرض")]
        [Range(80, int.MaxValue, ErrorMessage = "عرض نمی‌تواند کمتر از ۸۰ سانتی‌متر باشد.")]
        public int Width { get; set; }

        [Display(Name = "ارتفاع")]
        [Range(200, int.MaxValue, ErrorMessage = "ارتفاع نمی‌تواند کمتر از ۲۰۰ سانتی‌متر باشد.")]
        public int Height { get; set; }

        [Display(Name = "تعداد")]
        [Range(1, int.MaxValue, ErrorMessage = "تعداد باید حداقل ۱ باشد.")]
        public int Count { get; set; }

        /// <summary>تعداد تکه‌های عرض.</summary>
        [Display(Name = "تعداد تکه")]
        [Range(2, 3, ErrorMessage = "تعداد تکه باید ۲ یا ۳ باشد.")]
        public int PartCount { get; set; }

        /// <summary>آیا تکه‌ها مساوی‌اند؟</summary>
        [Display(Name = "تکه‌های مساوی")]
        public bool IsEqualParts { get; set; }

        /// <summary>قیمت پایه (مجموع اجزای پرده).</summary>
        [Display(Name = "قیمت پایه")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal BasePrice { get; set; }

        [Display(Name = "نرخ کارمزد")]
        public Guid CommissionRateId { get; set; }

        /// <summary>درصد کارمزد.</summary>
        [Display(Name = "درصد کارمزد")]
        public int CommissionPercent { get; set; }

        /// <summary>مبلغ کارمزد.</summary>
        [Display(Name = "مبلغ کارمزد")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal CommissionAmount { get; set; }

        /// <summary>قیمت پایه + کارمزد.</summary>
        [Display(Name = "قیمت با کارمزد")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal PriceWithFee { get; set; }

        [Display(Name = "نوع پست")]
        public Guid DeliveryMethodId { get; set; }

        /// <summary>هزینه پست.</summary>
        [Display(Name = "هزینه پست")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal DeliveryAmount { get; set; }

        /// <summary>شناسه کد تخفیف (اختیاری).</summary>
        [Display(Name = "کد تخفیف")]
        public Guid? DiscountId { get; set; }

        /// <summary>درصد کد تخفیف.</summary>
        [Display(Name = "درصد تخفیف")]
        public int DiscountPercent { get; set; }

        /// <summary>مبلغ تخفیف محاسبه‌شده.</summary>
        [Display(Name = "مبلغ تخفیف")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal DiscountAmount { get; set; }

        /// <summary>قیمت نهایی پرداختی.</summary>
        [Display(Name = "قیمت نهایی")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal TotalAmount { get; set; }

        /// <summary>وضعیت پرداخت.</summary>
        [Display(Name = "پرداخت نهایی")]
        public bool IsFinaly { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; }

        [ForeignKey(nameof(SubCategoryId))]
        public Category SubCategory { get; set; }

        [ForeignKey(nameof(DeliveryMethodId))]
        public DeliveryMethod DeliveryMethod { get; set; }

        [ForeignKey(nameof(CommissionRateId))]
        public CommissionRate CommissionRate { get; set; }

        [ForeignKey(nameof(DiscountId))]
        public Discount Discount { get; set; }

        public ICollection<OrderWidthPart> WidthParts { get; set; } = new List<OrderWidthPart>();

        #endregion
    }
}
