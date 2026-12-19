using MadWin.Domain.Entities.Products;

namespace MadWin.Domain.Interfaces
{
    /// <summary>
    /// Repository for products with their brand, colors and galleries.
    /// </summary>
    public interface IProductRepository : IGenericRepository<Product>
    {
        /// <summary>همهٔ محصولات برای پنل مدیریت (با برند و دسته).</summary>
        Task<List<Product>> GetAllProductsAsync();

        /// <summary>یک محصول با تمام جزئیات (گالری، رنگ‌ها، برند، دسته) — no-tracking.</summary>
        Task<Product?> GetProductByIdAsync(Guid productId);

        /// <summary>یک محصولِ ردیابی‌شده با رنگ‌ها (برای ویرایش).</summary>
        Task<Product?> GetTrackedProductForUpdateAsync(Guid productId);

        /// <summary>محصول فعال بر اساس اسلاگ (برای صفحهٔ محصول در فروشگاه).</summary>
        Task<Product?> GetProductBySlugAsync(string slug);

        /// <summary>فهرست محصولات قابل‌نمایش در فروشگاه (فقط فعال‌ها).</summary>
        Task<List<Product>> GetProductsForShowAsync(Guid? categoryId = null, Guid? brandId = null);

        /// <summary>محصول‌های یک دسته (برای صفحهٔ دسته‌بندی).</summary>
        Task<List<Product>> GetProductsByCategoryAsync(Guid categoryId);

        /// <summary>محصولات یک برند.</summary>
        Task<List<Product>> GetProductsByBrandAsync(Guid brandId);

        /// <summary>محصولات تخفیف‌دار برای نوار پیشنهادهای ویژه.</summary>
        Task<List<Product>> GetDiscountedProductsAsync(int count);

        Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null);

        Task<int> CountProductsAsync();

        Task<bool> CategoryIsReferencedAsync(Guid categoryId);

        /// <summary>ثبت سابقهٔ قیمت محصول.</summary>
        Task AddPriceHistoryAsync(Guid productId, decimal newPrice, decimal? oldPrice, string? note = null);

        Task SoftDeleteProductAsync(Guid productId);

        /// <summary>گالری محصول (فقط گالری‌های حذف‌نشده).</summary>
        Task<List<ProductGallery>> GetGalleriesByProductIdAsync(Guid productId);

        Task<ProductGallery?> GetGalleryByIdAsync(Guid galleryId);

        /// <summary>افزودن یک تصویر به گالری محصول.</summary>
        Task AddGalleryAsync(ProductGallery gallery);

        Task SoftDeleteGalleryAsync(Guid galleryId);
    }
}
