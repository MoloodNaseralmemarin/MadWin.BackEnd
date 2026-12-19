using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using MadWin.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace MadWin.Infrastructure.Repositories
{
    /// <summary>
    /// Dedicated repository for the <see cref="Brand"/> lookup table.
    /// Read queries are no-tracking; writes go through the change tracker.
    /// </summary>
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {
        private new readonly MadWinDBContext _context;

        public BrandRepository(MadWinDBContext context) : base(context)
        {
            _context = context;
        }

        public Task<List<Brand>> GetAllBrandsAsync()
        {
            return _context.Brands
                .AsNoTracking()
                .OrderBy(b => b.DisplayOrder)
                .ThenBy(b => b.Title)
                .ToListAsync();
        }

        /// <summary>برندهای فعال، مرتب بر اساس DisplayOrder سپس عنوان.</summary>
        public Task<List<Brand>> GetActiveBrandsAsync()
        {
            return _context.Brands
                .AsNoTracking()
                .Where(b => !b.IsDelete && b.IsActive)
                .OrderBy(b => b.DisplayOrder)
                .ThenBy(b => b.Title)
                .ToListAsync();
        }

        public Task<Brand?> GetBrandByIdAsync(Guid brandId)
        {
            return _context.Brands
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == brandId && !b.IsDelete);
        }

        /// <summary>بررسی یکتا بودن اسلاگ بین برندهای حذف‌نشده.</summary>
        public Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null)
        {
            return _context.Brands
                .AsNoTracking()
                .AnyAsync(b => !b.IsDelete
                    && b.Slug == slug
                    && (excludeId == null || b.Id != excludeId.Value));
        }

        /// <summary>آیا برند محصول فعال دارد؟ (حذف برندِ دارای محصول مسدود می‌شود.)</summary>
        public Task<bool> HasProductsAsync(Guid brandId)
        {
            return _context.Products
                .AsNoTracking()
                .AnyAsync(p => p.BrandId == brandId && !p.IsDelete);
        }

        public Task<int> CountBrandsAsync()
        {
            return _context.Brands
                .AsNoTracking()
                .CountAsync(b => !b.IsDelete);
        }

        public async Task SoftDeleteBrandAsync(Guid brandId)
        {
            var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == brandId);
            if (brand is not null)
            {
                brand.IsDelete = true;
                brand.LastUpdateDate = DateTime.UtcNow;
            }
        }
    }
}
