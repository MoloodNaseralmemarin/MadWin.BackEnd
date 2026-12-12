using MadWin.Domain.DTOs.Products;
using MadWin.Domain.DTOs.Users;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Entities.Properties;
using MadWin.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MadWin.Application.Services.Products
{
    public interface IProductService
    {
        Task<ProductForAdminViewModel> GetAllProducts(int pageId = 1, string filterTitleProduct = "");

        Task<IEnumerable<ShowProductListItemViewModel>> GetAllProductsByGroupId(int groupId);

        Task<List<SelectListItem>> GetCategoryForManageProduct(int groupId);
        Task<List<SelectListItem>> GetSubCategoryForManageProduct(int categoryId);

    }
}

     













       


