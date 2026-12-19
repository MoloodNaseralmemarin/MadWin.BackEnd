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

        /// <summary>Ù‡Ù…Ù‡Ù” Ù…Ø­ØµÙˆÙ„â€ŒÙ‡Ø§ Ø¨Ø§ Ø¯Ø³ØªÙ‡ Ùˆ Ø¨Ø±Ù†Ø¯ØŒ Ø¨Ø±Ø§ÛŒ Ù¾Ù†Ù„ Ù…Ø¯ÛŒØ±ÛŒØª.</summary>
        public Task<List<Product>> GetAllProductsAsync()
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductGalleries)
                .OrderByDescending(p => p.CreateDate)
                .ToListAsync();
        }

        /// <summary>ÛŒÚ© Ù…Ø­ØµÙˆÙ„ Ø¨Ø§ Ú©Ù„ Ø¬Ø²Ø¦ÛŒØ§Øª (Ú¯Ø§Ù„Ø±ÛŒØŒ Ø±Ù†Ú¯â€ŒÙ‡Ø§ØŒ Ø¨Ø±Ù†Ø¯ØŒ Ø¯Ø³ØªÙ‡).</summary>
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

        /// <summary>ÛŒÚ© Ù…Ø­ØµÙˆÙ„Ù Ø±Ø¯ÛŒØ§Ø¨ÛŒâ€ŒØ´Ø¯Ù‡ Ø¨Ø§ Ø±Ù†Ú¯â€ŒÙ‡Ø§ÛŒØ´ â€” ÙÙ‚Ø· Ø¨Ø±Ø§ÛŒ Ø¹Ù…Ù„ÛŒØ§Øª ÙˆÛŒØ±Ø§ÛŒØ´.</summary>
        public Task<Product?> GetTrackedProductForUpdateAsync(Guid productId)
        {
            return _context.Products
                .Include(p => p.ProductColors)
                .FirstOrDefaultAsync(p => p.Id == productId && !p.IsDelete);
        }

        /// <summary>Ù…Ø­ØµÙˆÙ„Ù ÙØ¹Ø§Ù„ Ø¨Ø± Ø§Ø³Ø§Ø³ Ø§Ø³Ù„Ø§Ú¯ØŒ Ø¨Ø§ Ú¯Ø§Ù„Ø±ÛŒ Ùˆ Ø±Ù†Ú¯â€ŒÙ‡Ø§.</summary>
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
        /// ÙÙ‡Ø±Ø³Øª Ù…Ø­ØµÙˆÙ„Ø§Øª Ù‚Ø§Ø¨Ù„â€ŒÙ†Ù…Ø§ÛŒØ´ Ø¯Ø± ÙØ±ÙˆØ´Ú¯Ø§Ù‡: ÙÙ‚Ø· Ù…Ø­ØµÙˆÙ„â€ŒÙ‡Ø§ÛŒ Ø­Ø°Ùâ€ŒÙ†Ø´Ø¯Ù‡ Ùˆ Ù…ÙˆØ¬ÙˆØ¯ØŒ
        /// Ø¨Ø§ Ø§Ù…Ú©Ø§Ù† ÙÛŒÙ„ØªØ± Ø¨Ø± Ø§Ø³Ø§Ø³ Ø¯Ø³ØªÙ‡ ÛŒØ§ Ø¨Ø±Ù†Ø¯. Ù…Ø±ØªØ¨: Ø¬Ø¯ÛŒØ¯ØªØ±ÛŒÙ† Ø§Ø¨ØªØ¯Ø§.
        /// </summary>
        public Task<List<Product>> GetProductsForShowAsync(Guid? categoryId = null, Guid? brandId = null)
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductGalleries)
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

        /// <summary>Ù…Ø­ØµÙˆÙ„Ø§Øª Ø¯Ø§Ø±Ø§ÛŒ ØªØ®ÙÛŒÙ â€” Ø¨Ø±Ø§ÛŒ Ù†ÙˆØ§Ø± Ù¾ÛŒØ´Ù†Ù‡Ø§Ø¯Ù‡Ø§ÛŒ ÙˆÛŒÚ˜Ù‡.</summary>
        public Task<List<Product>> GetDiscountedProductsAsync(int count)
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductGalleries)
                .Where(p => !p.IsDelete && p.IsAvailable && p.DiscountedPrice != null && p.DiscountedPrice < p.Price)
                .OrderByDescending(p => p.CreateDate)
                .Take(count)
                .ToListAsync();
        }

        /// <summary>Ø¨Ø±Ø±Ø³ÛŒ ÛŒÚ©ØªØ§ Ø¨ÙˆØ¯Ù† Ø§Ø³Ù„Ø§Ú¯ Ø¨ÛŒÙ† Ù…Ø­ØµÙˆÙ„â€ŒÙ‡Ø§ÛŒ Ø­Ø°Ùâ€ŒÙ†Ø´Ø¯Ù‡ (Ø§Ø³Ù„Ø§Ú¯ Ø§Ø®ØªÛŒØ§Ø±ÛŒ Ø§Ø³Øª).</summary>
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

        /// <summary>Ø¢ÛŒØ§ Ø¯Ø³ØªÙ‡ ØªÙˆØ³Ø· Ù…Ø­ØµÙˆÙ„ÛŒ Ø±ÙØ±Ù†Ø³ Ø´Ø¯Ù‡ Ø§Ø³ØªØŸ</summary>
        public Task<bool> CategoryIsReferencedAsync(Guid categoryId)
        {
            return _context.Products
                .AsNoTracking()
                .AnyAsync(p => p.CategoryId == categoryId && !p.IsDelete);
        }

        /// <summary>
        /// Ø«Ø¨Øª Ø³Ø§Ø¨Ù‚Ù‡Ù” Ù‚ÛŒÙ…Øª. Ù‚ÛŒÙ…Øª Ù†Ù‡Ø§ÛŒÛŒ ÙØ§Ú©ØªÙˆØ± Ø¯Ø± FactorDetail.UnitPrice Ø§Ø³Ù†Ù¾â€ŒØ´Ø§Øª
        /// Ù…ÛŒâ€ŒØ´ÙˆØ¯ØŒ Ø§ÛŒÙ† Ø¬Ø¯ÙˆÙ„ ØµØ±ÙØ§Ù‹ ØªØ§Ø±ÛŒØ®Ú†Ù‡Ù” ØªØºÛŒÛŒØ±Ø§Øª Ø±Ø§ Ø¨Ø±Ø§ÛŒ Ù…Ø¯ÛŒØ±ÛŒØª Ù†Ú¯Ù‡ Ù…ÛŒâ€ŒØ¯Ø§Ø±Ø¯.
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

        /// <summary>Ø§ÙØ²ÙˆØ¯Ù† ÛŒÚ© ØªØµÙˆÛŒØ± Ø¨Ù‡ Ú¯Ø§Ù„Ø±ÛŒ Ù…Ø­ØµÙˆÙ„.</summary>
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
