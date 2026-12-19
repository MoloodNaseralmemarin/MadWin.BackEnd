using MadWin.Domain.Entities.Products;
using MadWin.Domain.Enums;
using MadWin.Domain.Interfaces;
using MadWin.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace MadWin.Infrastructure.Repositories
{
    /// <summary>
    /// Dedicated repository for the <see cref="Category"/> tree.
    /// Read queries are no-tracking; writes go through the change tracker.
    /// </summary>
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        private new readonly MadWinDBContext _context;

        public CategoryRepository(MadWinDBContext context) : base(context)
        {
            _context = context;
        }

        public Task<List<Category>> GetAllCategoriesAsync()
        {
            return _context.ProductGroups
                .AsNoTracking()
                .OrderBy(c => c.Kind)
                .ThenBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public Task<List<Category>> GetCategoriesByKindAsync(int kind)
        {
            return _context.ProductGroups
                .AsNoTracking()
                .Where(c => (int)c.Kind == kind && !c.IsDelete)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public Task<List<Category>> GetSubCategoriesAsync(Guid parentId)
        {
            return _context.ProductGroups
                .AsNoTracking()
                .Where(c => c.ParentId == parentId && !c.IsDelete)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public Task<Category?> GetCategoryByCategoryIdAsync(Guid categoryId)
        {
            return _context.ProductGroups
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == categoryId && !c.IsDelete);
        }

        /// <summary>
        /// ریشه‌های فعال برای منوی سایت — فقط دسته‌های نوع آماده (Kind = 1)،
        /// مرتب بر اساس DisplayOrder سپس عنوان.
        /// </summary>
        public Task<List<Category>> GetCategoriesForShowAsync()
        {
            return _context.ProductGroups
                .AsNoTracking()
                .Where(c => !c.IsDelete
                    && c.IsActive
                    && c.ShowInMenu
                    && c.ParentId == null
                    && c.Kind == CategoryKind.Ready)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public Task<List<Category>> GetSubCategoriesForShowAsync(Guid categoryId)
        {
            return _context.ProductGroups
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.IsActive && c.ShowInMenu && c.ParentId == categoryId)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public Task<List<Category>> GetCategoriesForAddAsync()
        {
            return _context.ProductGroups
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.ParentId == null)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public Task<List<Category>> GetSubCategoriesForAddAsync(Guid categoryId)
        {
            return _context.ProductGroups
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.ParentId == categoryId)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public Task<int> CountCategoriesAsync()
        {
            return _context.ProductGroups
                .AsNoTracking()
                .CountAsync(c => !c.IsDelete);
        }

        /// <summary>بررسی یکتا بودن اسلاگ بین دسته‌های حذف‌نشده.</summary>
        public Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null)
        {
            return _context.ProductGroups
                .AsNoTracking()
                .AnyAsync(c => !c.IsDelete
                    && c.Slug == slug
                    && (excludeId == null || c.Id != excludeId.Value));
        }

        /// <summary>بررسی وجود زیردسته‌های فعال برای یک دسته.</summary>
        public Task<bool> HasActiveChildrenAsync(Guid categoryId)
        {
            return _context.ProductGroups
                .AsNoTracking()
                .AnyAsync(c => c.ParentId == categoryId && !c.IsDelete);
        }

        public async Task SoftDeleteFromCategoryAsync(IEnumerable<Guid> categoryIds)
        {
            var ids = categoryIds.ToList();
            var categories = await _context.ProductGroups
                .Where(c => ids.Contains(c.Id))
                .ToListAsync();

            foreach (var category in categories)
            {
                category.IsDelete = true;
                category.LastUpdateDate = DateTime.UtcNow;
            }
        }
    }
}
