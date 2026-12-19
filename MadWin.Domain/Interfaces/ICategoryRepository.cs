using MadWin.Domain.Entities.Products;
using System;
using System.Collections.Generic;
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

        Task<Category?> GetCategoryByCategoryIdAsync(Guid categoryId);

        /// <summary>رویشه‌های فعال و قابل‌نمایش در منو (فقط دسته‌های نوع آماده).</summary>
        Task<List<Category>> GetCategoriesForShowAsync();

        Task<List<Category>> GetSubCategoriesForShowAsync(Guid categoryId);

        Task<List<Category>> GetCategoriesForAddAsync();

        Task<List<Category>> GetSubCategoriesForAddAsync(Guid categoryId);

        Task<int> CountCategoriesAsync();

        /// <summary>بررسی یکتا بودن اسلاگ (با امکان حذف یک شناسه از بررسی).</summary>
        Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null);

        /// <summary>آیا این دسته زیردسته‌ی فعال دارد؟</summary>
        Task<bool> HasActiveChildrenAsync(Guid categoryId);

        Task SoftDeleteFromCategoryAsync(IEnumerable<Guid> categoryIds);
    }
}
