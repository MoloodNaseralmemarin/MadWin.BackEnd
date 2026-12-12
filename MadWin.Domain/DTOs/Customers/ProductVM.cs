using MadWin.Domain.Entities.Products;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MadWin.Domain.DTOs.Customers
{
    public class ProductVM
    {
        public  Product Product { get; set; }=new Product();

        [ValidateNever]
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
        [ValidateNever]
        public  IEnumerable<SelectListItem> Categories { get; set; }
    }
}
