using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.CurtainComponents;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// Legacy mapping of a selected calculation model to a category pair.
    /// Superseded by <see cref="CurtainComponents.CurtainComponentProductGroup"/>;
    /// kept temporarily for migration, will be removed later.
    /// </summary>
    [Table("CategorySelectedCalculationModels", Schema = "Catalog")]
    public class CategorySelectedCalculationModel : BaseEntity
    {
        #region Properties

        public Guid CategoryId { get; set; }

        public Guid SubCategoryId { get; set; }

        public Guid CalculationId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(CalculationId))]
        public CurtainComponent CurtainComponents { get; set; }

        #endregion
    }
}
