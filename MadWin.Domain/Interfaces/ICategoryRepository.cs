using MadWin.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MadWin.Domain.Interfaces
{
    /// <summary>
    /// Repository for the category tree (ProductGroup was renamed to Category).
    /// </summary>
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<List<Category>> GetAllCategoriesAsync();

        Task<List<Category>> GetCategoriesByKindAsync(int kind);

        Task<List<Category>> GetSubCategoriesAsync(Guid parentId);

        Task<Category> GetCategoryByCategoryIdAsync(Guid categoryId);

        Task<List<Category>> GetCategoriesForShowAsync();

        Task<List<Category>> GetSubCategoriesForShowAsync(Guid categoryId);

        Task<List<Category>> GetCategoriesForAddAsync();

        Task<List<Category>> GetSubCategoriesForAddAsync(Guid categoryId);

        Task<int> CountCategoriesAsync();

        Task SoftDeleteFromCategoryAsync(IEnumerable<Guid> categoryIds);
    }
}
