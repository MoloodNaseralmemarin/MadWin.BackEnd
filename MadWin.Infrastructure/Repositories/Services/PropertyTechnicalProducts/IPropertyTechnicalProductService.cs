using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MadWin.Domain.Entities.Properties;


namespace MadWin.Infrastructure.Repositories.Services.PropertyTechnicalProducts
{
    public interface IPropertyTechnicalProductService
    {
        List<PropertyTechnicalProduct> listPropertyTechnicalProductByProductId(int productId);
    }
}
