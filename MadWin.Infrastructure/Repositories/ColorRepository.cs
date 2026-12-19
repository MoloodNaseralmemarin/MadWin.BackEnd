using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using MadWin.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace MadWin.Infrastructure.Repositories
{
    /// <summary>
    /// Dedicated repository for the <see cref="Color"/> lookup table.
    /// </summary>
    public class ColorRepository : GenericRepository<Color>, IColorRepository
    {
        private new readonly MadWinDBContext _context;

        public ColorRepository(MadWinDBContext context) : base(context)
        {
            _context = context;
        }

        public Task<List<Color>> GetAllColorsAsync()
        {
            return _context.Colors
                .AsNoTracking()
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        /// <summary>رنگ‌های فعال، مرتب بر اساس DisplayOrder سپس عنوان.</summary>
        public Task<List<Color>> GetActiveColorsAsync()
        {
            return _context.Colors
                .AsNoTracking()
                .Where(c => !c.IsDelete && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public Task<Color?> GetColorByIdAsync(Guid colorId)
        {
            return _context.Colors
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == colorId && !c.IsDelete);
        }

        public Task<List<Color>> GetColorsByIdsAsync(IEnumerable<Guid> colorIds)
        {
            var ids = colorIds.ToList();
            return _context.Colors
                .AsNoTracking()
                .Where(c => ids.Contains(c.Id) && !c.IsDelete && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }

        /// <summary>آیا رنگ در محصولی استفاده شده است؟</summary>
        public Task<bool> ColorInUseAsync(Guid colorId)
        {
            return _context.ProductColors
                .AsNoTracking()
                .AnyAsync(pc => pc.ColorId == colorId && !pc.IsDelete);
        }

        public Task<int> CountColorsAsync()
        {
            return _context.Colors
                .AsNoTracking()
                .CountAsync(c => !c.IsDelete);
        }

        public async Task SoftDeleteColorAsync(Guid colorId)
        {
            var color = await _context.Colors.FirstOrDefaultAsync(c => c.Id == colorId);
            if (color is not null)
            {
                color.IsDelete = true;
                color.LastUpdateDate = DateTime.UtcNow;
            }
        }
    }
}
