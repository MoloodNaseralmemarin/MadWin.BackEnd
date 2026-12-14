using MadWin.Domain.DTOs.ProductGroups;
using MadWin.Domain.Entities.Products;

namespace MadWin.Application.Services
{
    public interface IProductGroupService
    {
        Task<IEnumerable<Category>> AllProductGroupsAsync();
        Task<ProductGroupForAdminDto> GetAllProductGroupsAsync(int pageId = 1, string filterTitle = "");
    }
}
