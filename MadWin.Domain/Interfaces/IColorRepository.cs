using MadWin.Domain.Entities.Products;

namespace MadWin.Domain.Interfaces
{
    /// <summary>
    /// Repository for the color lookup table. Each product may use at most
    /// two colors — that rule is enforced in the product service, not here.
    /// </summary>
    public interface IColorRepository : IGenericRepository<Color>
    {
        Task<List<Color>> GetAllColorsAsync();

        /// <summary>رنگ‌های فعال برای فرم انتخاب رنگ محصول.</summary>
        Task<List<Color>> GetActiveColorsAsync();

        Task<Color?> GetColorByIdAsync(Guid colorId);

        Task<List<Color>> GetColorsByIdsAsync(IEnumerable<Guid> colorIds);

        Task<bool> ColorInUseAsync(Guid colorId);

        Task<int> CountColorsAsync();

        Task SoftDeleteColorAsync(Guid colorId);
    }
}
