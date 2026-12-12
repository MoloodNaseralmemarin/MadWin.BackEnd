using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.CurtainComponents;

namespace MadWin.Domain.Entities.Products
{
    public class CategorySelectedCalculationModel : BaseEntity
    {
        #region Properties

        public int CategoryId { get; set; }

        public int SubCategoryId { get; set; }

        public int CalculationId { get; set; }

        #endregion

        #region Relations

        public CurtainComponent CurtainComponents { get; set; }

        #endregion
    }
}
