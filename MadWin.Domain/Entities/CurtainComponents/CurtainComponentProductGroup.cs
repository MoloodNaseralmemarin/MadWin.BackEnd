using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.CurtainComponents;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.CurtainComponents
{
    /// <summary>
    /// Maps a curtain component to the category (and optional sub-category) it
    /// belongs to. Composite uniqueness prevents pricing the same component
    /// twice for one category.
    /// </summary>
    [Table("CurtainComponentCategories", Schema = "Catalog")]
    public class CurtainComponentProductGroup : BaseEntity
    {
        #region Properties

        [Display(Name = "دسته اصلی")]
        public Guid CategoryId { get; set; }

        [Display(Name = "دسته فرعی")]
        public Guid SubCategoryId { get; set; }

        [Display(Name = "جزء پرده")]
        public Guid CurtainComponentId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(CurtainComponentId))]
        public CurtainComponent Calculation { get; set; }

        #endregion
    }
}
