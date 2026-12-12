

using MadWin.Domain.Entities.Products;

namespace MadWin.Infrastructure.Repositories.Services.ProductImages
{
    public interface IProductImageService
    {

        List<ProductGallery> ListProductImageByProductId(int productId);
        void AddProductImage(ProductGallery productImage);
    }
}
