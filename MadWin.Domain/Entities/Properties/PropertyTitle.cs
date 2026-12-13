using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Properties
{
    /// <summary>
    /// A group of product properties (e.g. "General", "Technical").
    /// </summary>
    [Table("PropertyTitles", Schema = "Catalog")]
    public class PropertyTitle : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "لطفاً عنوان را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; }

        #endregion

        #region Relationships

        public virtual List<Property> Properties { get; set; } = new List<Property>();

        #endregion
    }
}
