using System.Collections.Generic;
using MadWin.Domain.DTOs.ProductPropertise;

namespace MadWin.Infrastructure.Repositories.Services.ProductProperties
{
    public interface IProductPropertyService
    {
        List<ProductPropertyViewModel> listProductpropertyByProductId(int productId);
    }
}
