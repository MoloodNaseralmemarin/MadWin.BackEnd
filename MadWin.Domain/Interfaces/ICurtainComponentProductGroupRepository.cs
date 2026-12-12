using MadWin.Domain.DTOs.Calculations;
using MadWin.Domain.Entities.CurtainComponents;
namespace MadWin.Domain.Interfaces
{
    public interface ICurtainComponentProductGroupRepository :IGenericRepository<CurtainComponentProductGroup>
    {
        Task<IEnumerable<CurtainComponentProductGroupLookup>> CalculationByCategory(int categoryId, int subCategoryId);
    }
}
