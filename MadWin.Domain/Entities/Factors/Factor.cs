using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.DeliveryMethods;
using MadWin.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Factors
{
    /// <summary>
    /// An invoice for ready-made products (shopping-cart checkout).
    /// </summary>
    [Table("Factors", Schema = "Factors")]
    public class Factor : BaseEntity
    {
        #region Properties

        [Display(Name = "کاربر")]
        [Required]
        public Guid UserId { get; set; }

        /// <summary>شناسه نوع پست.</summary>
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

        /// <summary>جمع کل محصولات (پیش از تخفیف و پست).</summary>
        [Display(Name = "جمع کل محصولات")]
        [Required]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal SubTotal { get; set; }

        /// <summary>فاکتور پرداخت‌شده و نهایی‌شده.</summary>
        [Display(Name = "پرداخت نهایی")]
        public bool IsFinaly { get; set; }

        /// <summary>قیمت نهایی پرداختی.</summary>
        [Display(Name = "قیمت نهایی")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal TotalAmount { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }

        public virtual List<FactorDetail> FactorDetails { get; set; } = new List<FactorDetail>();

        public virtual List<UserDiscountCode> UserDiscountCodes { get; set; } = new List<UserDiscountCode>();

        [ForeignKey(nameof(DeliveryMethodId))]
        public DeliveryMethod DeliveryMethod { get; set; }

        #endregion
    }
}
