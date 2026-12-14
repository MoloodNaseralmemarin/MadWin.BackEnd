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
        private readonly MadWinDBContext _context;

        public CategoryRepository(MadWinDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Kind)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesByKindAsync(int kind)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => (int)c.Kind == kind && !c.IsDelete)
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<Category>> GetSubCategoriesAsync(Guid parentId)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.ParentId == parentId && !c.IsDelete)
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<Category> GetCategoryByCategoryIdAsync(Guid categoryId)
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == categoryId && !c.IsDelete);
        }

        public async Task<List<Category>> GetCategoriesForShowAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.IsActive && c.ShowInMenu && c.ParentId == null)
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<Category>> GetSubCategoriesForShowAsync(Guid categoryId)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.IsActive && c.ShowInMenu && c.ParentId == categoryId)
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesForAddAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.ParentId == null)
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<Category>> GetSubCategoriesForAddAsync(Guid categoryId)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.ParentId == categoryId)
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<int> CountCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .CountAsync(c => !c.IsDelete);
        }

        public async Task SoftDeleteFromCategoryAsync(IEnumerable<Guid> categoryIds)
        {
            var ids = categoryIds.ToList();
            var categories = await _context.Categories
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
