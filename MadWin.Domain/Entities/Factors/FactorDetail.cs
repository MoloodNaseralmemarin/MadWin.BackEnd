using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Products;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Factors
{
    /// <summary>
    /// One ready-made product line of a <see cref="Factor"/>.
    /// </summary>
    [Table("FactorDetails", Schema = "Factors")]
    public class FactorDetail : BaseEntity
    {
        #region Properties

        [Display(Name = "فاکتور")]
        [Required]
        public Guid FactorId { get; set; }

        [Display(Name = "محصول")]
        [Required]
        public Guid ProductId { get; set; }

        /// <summary>تعداد.</summary>
        [Display(Name = "تعداد")]
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "تعداد باید حداقل ۱ باشد.")]
        public int Quantity { get; set; }

        /// <summary>آیا آیتم جدید است.</summary>
        [Display(Name = "آیتم جدید")]
        public bool? IsNew { get; set; }

        /// <summary>قیمت واحد در زمان ثبت فاکتور.</summary>
        [Display(Name = "قیمت واحد")]
        [Required]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal UnitPrice { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(FactorId))]
        public Factor Factor { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        #endregion
    }
}
