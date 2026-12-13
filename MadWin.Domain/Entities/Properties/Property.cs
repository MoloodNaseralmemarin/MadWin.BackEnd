using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Properties
{
    /// <summary>
    /// A product property (e.g. colour) grouped under a <see cref="PropertyTitle"/>.
    /// </summary>
    [Table("Properties", Schema = "Catalog")]
    public class Property : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "لطفاً عنوان را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; }

        [Display(Name = "گروه ویژگی")]
        public Guid PropertyTitleId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(PropertyTitleId))]
        public PropertyTitle PropertyTitle { get; set; }

        public virtual List<ProductProperty> ProductProperties { get; set; } = new List<ProductProperty>();

        #endregion
    }
}
