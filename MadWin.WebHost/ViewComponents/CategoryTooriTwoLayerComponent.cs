using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MadWin.Application.Services.Products;

namespace MadWin.WebHost.ViewComponents
{
    public class CategoryTooriTwoLayerComponent : ViewComponent
    {
        private readonly IProductService _productService;
        public CategoryTooriTwoLayerComponent(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var products =await _productService.GetAllProductsByGroupId(7);
            if (!products.Any())
                return Content("");
            return await Task.FromResult((IViewComponentResult)View("CategoryTooriTwoLayer", products));
        }
    }
}
