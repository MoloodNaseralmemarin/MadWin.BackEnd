using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Products;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Properties
{
    /// <summary>
    /// The technical-specification value of a <see cref="Product"/> for a
    /// given <see cref="PropertyTechnical"/>.
    /// </summary>
    [Table("PropertyTechnicalProducts", Schema = "Catalog")]
    public class PropertyTechnicalProduct : BaseEntity
    {
        #region Properties

        [Display(Name = "محصول")]
        public Guid ProductId { get; set; }

        [Display(Name = "مشخصه فنی")]
        public Guid PropertyTechnicalId { get; set; }

        [Display(Name = "مقدار")]
        [Required(ErrorMessage = "لطفاً مقدار را وارد کنید.")]
        [MaxLength(300)]
        public string Value { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        [ForeignKey(nameof(PropertyTechnicalId))]
        public PropertyTechnical PropertyTechnical { get; set; }

        #endregion
    }
}
