
using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.CurtainComponents;

namespace MadWin.Domain.Entities.CurtainComponents
{
    public class CurtainComponentProductGroup : BaseEntity
    {
        #region Properties

        public int CategoryId { get; set; }

        public int SubCategoryId { get; set; }

        public int CurtainComponentId { get; set; }

        #endregion

        #region Relations

        public CurtainComponent Calculation { get; set; }

        #endregion
    }
}
