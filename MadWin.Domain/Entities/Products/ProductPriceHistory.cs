using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MadWin.Domain.Entities.Common;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// سابقهٔ تغییر قیمت محصول. قیمت نهایی فاکتور همواره در
    /// <c>FactorDetail.UnitPrice</c> اسنپ‌شات می‌شود، اما این جدول امکان پیگیری
    /// تاریخچهٔ قیمت‌های یک محصول را برای مدیریت فراهم می‌کند.
    /// </summary>
    [Table("ProductPriceHistories", Schema = "Production")]
    public class ProductPriceHistory : BaseEntity
    {
        #region Properties

        [Display(Name = "محصول")]
        public Guid ProductId { get; set; }

        [Display(Name = "قیمت جدید")]
        [Required]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal Price { get; set; }

        [Display(Name = "قیمت قبلی")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal? OldPrice { get; set; }

        [Display(Name = "تاریخ تغییر")]
        public DateTime ChangedAt { get; set; }

        [MaxLength(500)]
        [Display(Name = "توضیح")]
        public string? Note { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        #endregion
    }
}
