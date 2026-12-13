using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Properties
{
    /// <summary>
    /// A technical specification name (e.g. "Material", "Roll width").
    /// </summary>
    [Table("PropertyTechnicals", Schema = "Catalog")]
    public class PropertyTechnical : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "لطفاً عنوان را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; }

        #endregion

        #region Relationships

        public virtual List<PropertyTechnicalProduct> PropertyTechnicalProducts { get; set; } = new List<PropertyTechnicalProduct>();

        #endregion
    }
}
