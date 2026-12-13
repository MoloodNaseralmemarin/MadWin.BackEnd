using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Products;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Properties
{
    /// <summary>
    /// Links a <see cref="Product"/> to a <see cref="Property"/> with an
    /// optional price difference.
    /// </summary>
    [Table("ProductProperties", Schema = "Catalog")]
    public class ProductProperty : BaseEntity
    {
        #region Properties

        [Display(Name = "محصول")]
        public Guid ProductId { get; set; }

        [Display(Name = "ویژگی")]
        public Guid PropertyId { get; set; }

        /// <summary>اختلاف قیمت این ویژگی (به ریال).</summary>
        [Display(Name = "اختلاف قیمت")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal Price { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        [ForeignKey(nameof(PropertyId))]
        public Property Property { get; set; }

        #endregion
    }
}
