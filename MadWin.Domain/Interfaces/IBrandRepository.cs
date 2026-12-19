using MadWin.Domain.Entities.Products;

namespace MadWin.Domain.Interfaces
{
    /// <summary>
    /// Repository for the product brand lookup table.
    /// </summary>
    public interface IBrandRepository : IGenericRepository<Brand>
    {
        Task<List<Brand>> GetAllBrandsAsync();

        /// <summary>برندهای فعال برای نمایش در فروشگاه و فرم محصول.</summary>
        Task<List<Brand>> GetActiveBrandsAsync();

        Task<Brand?> GetBrandByIdAsync(Guid brandId);

        Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null);

        Task<bool> HasProductsAsync(Guid brandId);

        Task<int> CountBrandsAsync();

        Task SoftDeleteBrandAsync(Guid brandId);
    }
}
