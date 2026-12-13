using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.CurtainComponents
{
    /// <summary>
    /// A priced component of a custom-made curtain (fabric, zipper, ribbon,
    /// magnet, sewing labour, packaging, ...). Used by the pricing engine.
    /// </summary>
    [Table("CurtainComponents", Schema = "Catalog")]
    public class CurtainComponent : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "عنوان را وارد کنید.")]
        [MaxLength(200)]
        public string Name { get; set; }

        /// <summary>قیمت واحد ملاک محاسبه (به ریال).</summary>
        [Display(Name = "قیمت واحد")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal UnitPrice { get; set; }

        #endregion

        #region Relationships

        public virtual List<CurtainComponentDetail> CurtainComponentDetails { get; set; } = new List<CurtainComponentDetail>();

        #endregion
    }
}
