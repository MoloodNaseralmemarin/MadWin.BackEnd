using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MadWin.Domain.Entities.Common;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// رنگِ یک محصول. این جدول واسط است و هر محصول حداکثر دو رکورد در آن می‌تواند
    /// داشته باشد (قانون «دو رنگ برای هر محصول» در سرویس اعمال می‌شود).
    /// </summary>
    [Table("ProductColors", Schema = "Production")]
    public class ProductColor : BaseEntity
    {
        #region Properties

        [Display(Name = "محصول")]
        public Guid ProductId { get; set; }

        [Display(Name = "رنگ")]
        public Guid ColorId { get; set; }

        /// <summary>ردیف رنگ در نمایش محصول: ۱ = رنگ اصلی، ۲ = رنگ دوم.</summary>
        [Display(Name = "ترتیب رنگ")]
        public int DisplayOrder { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        [ForeignKey(nameof(ColorId))]
        public Color Color { get; set; }

        #endregion
    }
}
