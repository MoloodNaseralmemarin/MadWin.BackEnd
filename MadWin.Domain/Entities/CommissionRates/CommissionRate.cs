using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Orders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.CommissionRates
{
    /// <summary>
    /// The sewing-fee percentage applied to a custom order, based on the
    /// number of width parts and whether they are equal.
    /// </summary>
    [Table("CommissionRates", Schema = "Orders")]
    public class CommissionRate : BaseEntity
    {
        #region Properties

        /// <summary>تعداد تکه (۲ یا ۳).</summary>
        [Display(Name = "تعداد تکه")]
        [Range(2, 3, ErrorMessage = "تعداد تکه باید ۲ یا ۳ باشد.")]
        public int PartCount { get; set; }

        /// <summary>آیا تکه‌ها مساوی‌اند؟</summary>
        [Display(Name = "تکه‌های مساوی")]
        public bool IsEqualParts { get; set; }

        /// <summary>درصد کارمزد.</summary>
        [Display(Name = "درصد کارمزد")]
        [Range(0, 100, ErrorMessage = "درصد کارمزد باید بین ۰ تا ۱۰۰ باشد.")]
        public int CommissionPercent { get; set; }

        [Display(Name = "توضیح مختصر")]
        [MaxLength(500)]
        public string ShortDescription { get; set; }

        #endregion

        #region Relationships

        public virtual List<Order> Orders { get; set; } = new List<Order>();

        #endregion
    }
}
