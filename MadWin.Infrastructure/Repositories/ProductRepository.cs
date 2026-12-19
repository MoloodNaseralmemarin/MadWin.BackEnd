using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using MadWin.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace MadWin.Infrastructure.Repositories
{
    /// <summary>
    /// Dedicated repository for <see cref="Product"/>. Every read query is
    /// no-tracking and eager-loads only what the consuming layer needs:
    /// category, brand, colors and galleries. Write paths fetch a tracked
    /// entity explicitly via <see cref="GetTrackedProductForUpdateAsync"/>.
    /// </summary>
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private new readonly MadWinDBContext _context;

        public ProductRepository(MadWinDBContext context) : base(context)
        {
            _context = context;
        }

        /// <summary>همهٔ محصول‌ها با دسته و برند، برای پنل مدیریت.</summary>
        public Task<List<Product>> GetAllProductsAsync()
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .OrderByDescending(p => p.CreateDate)
                .ToListAsync();
        }

        /// <summary>یک محصول با کل جزئیات (گالری، رنگ‌ها، برند، دسته).</summary>
        public Task<Product?> GetProductByIdAsync(Guid productId)
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductGalleries)
                .FirstOrDefaultAsync(p => p.Id == productId && !p.IsDelete);
        }

        /// <summary>یک محصولِ ردیابی‌شده با رنگ‌هایش — فقط برای عملیات ویرایش.</summary>
        public Task<Product?> GetTrackedProductForUpdateAsync(Guid productId)
        {
            return _context.Products
                .Include(p => p.ProductColors)
                .FirstOrDefaultAsync(p => p.Id == productId && !p.IsDelete);
        }

        /// <summary>محصولِ فعال بر اساس اسلاگ، با گالری و رنگ‌ها.</summary>
        public Task<Product?> GetProductBySlugAsync(string slug)
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductGalleries)
                .FirstOrDefaultAsync(p => p.Slug == slug && !p.IsDelete);
        }

        /// <summary>
        /// فهرست محصولات قابل‌نمایش در فروشگاه: فقط محصول‌های حذف‌نشده و موجود،
        /// با امکان فیلتر بر اساس دسته یا برند. مرتب: جدیدترین ابتدا.
        /// </summary>
        public Task<List<Product>> GetProductsForShowAsync(Guid? categoryId = null, Guid? brandId = null)
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Where(p => !p.IsDelete && p.IsAvailable)
                .Where(p => categoryId == null || p.CategoryId == categoryId.Value)
                .Where(p => brandId == null || p.BrandId == brandId.Value)
                .OrderByDescending(p => p.CreateDate)
                .ToListAsync();
        }

        public Task<List<Product>> GetProductsByCategoryAsync(Guid categoryId)
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.Brand)
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Where(p => p.CategoryId == categoryId && !p.IsDelete && p.IsAvailable)
                .OrderByDescending(p => p.CreateDate)
                .ToListAsync();
        }

        public Task<List<Product>> GetProductsByBrandAsync(Guid brandId)
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Where(p => p.BrandId == brandId && !p.IsDelete && p.IsAvailable)
                .OrderByDescending(p => p.CreateDate)
                .ToListAsync();
        }

        /// <summary>محصولات دارای تخفیف — برای نوار پیشنهادهای ویژه.</summary>
        public Task<List<Product>> GetDiscountedProductsAsync(int count)
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Where(p => !p.IsDelete && p.IsAvailable && p.DiscountedPrice != null && p.DiscountedPrice < p.Price)
                .OrderByDescending(p => p.CreateDate)
                .Take(count)
                .ToListAsync();
        }

        /// <summary>بررسی یکتا بودن اسلاگ بین محصول‌های حذف‌نشده (اسلاگ اختیاری است).</summary>
        public Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null)
        {
            return _context.Products
                .AsNoTracking()
                .AnyAsync(p => !p.IsDelete
                    && p.Slug == slug
                    && (excludeId == null || p.Id != excludeId.Value));
        }

        public Task<int> CountProductsAsync()
        {
            return _context.Products
                .AsNoTracking()
                .CountAsync(p => !p.IsDelete);
        }

        /// <summary>آیا دسته توسط محصولی رفرنس شده است؟</summary>
        public Task<bool> CategoryIsReferencedAsync(Guid categoryId)
        {
            return _context.Products
                .AsNoTracking()
                .AnyAsync(p => p.CategoryId == categoryId && !p.IsDelete);
        }

        /// <summary>
        /// ثبت سابقهٔ قیمت. قیمت نهایی فاکتور در FactorDetail.UnitPrice اسنپ‌شات
        /// می‌شود، این جدول صرفاً تاریخچهٔ تغییرات را برای مدیریت نگه می‌دارد.
        /// </summary>
        public async Task AddPriceHistoryAsync(Guid productId, decimal newPrice, decimal? oldPrice, string? note = null)
        {
            await _context.ProductPriceHistories.AddAsync(new ProductPriceHistory
            {
                ProductId = productId,
                Price = newPrice,
                OldPrice = oldPrice,
                ChangedAt = DateTime.UtcNow,
                Note = note
            });
        }

        public async Task SoftDeleteProductAsync(Guid productId)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
            if (product is not null)
            {
                product.IsDelete = true;
                product.LastUpdateDate = DateTime.UtcNow;
            }
        }

        public Task<List<ProductGallery>> GetGalleriesByProductIdAsync(Guid productId)
        {
            return _context.ProductGalleries
                .AsNoTracking()
                .Where(g => g.ProductId == productId && !g.IsDelete)
                .OrderBy(g => g.DisplayOrder)
                .ThenByDescending(g => g.CreateDate)
                .ToListAsync();
        }

        public Task<ProductGallery?> GetGalleryByIdAsync(Guid galleryId)
        {
            return _context.ProductGalleries
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == galleryId && !g.IsDelete);
        }

        /// <summary>افزودن یک تصویر به گالری محصول.</summary>
        public async Task AddGalleryAsync(ProductGallery gallery)
        {
            gallery.CreateDate = DateTime.UtcNow;
            gallery.LastUpdateDate = DateTime.UtcNow;
            gallery.IsDelete = false;
            await _context.ProductGalleries.AddAsync(gallery);
        }

        public async Task SoftDeleteGalleryAsync(Guid galleryId)
        {
            var gallery = await _context.ProductGalleries.FirstOrDefaultAsync(g => g.Id == galleryId);
            if (gallery is not null)
            {
                gallery.IsDelete = true;
                gallery.LastUpdateDate = DateTime.UtcNow;
            }
        }
    }
}
