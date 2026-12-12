using MadWin.Domain.DTOs.ProductGroups;
using MadWin.Domain.DTOs.Products;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadWin.Application.Services
{
    public class ProductGroupService:IProductGroupService
    {
        public IProductGroupRepository _productGroupRepository { get; set; }
        public ProductGroupService(IProductGroupRepository productGroupRepository)
        {
             _productGroupRepository = productGroupRepository;   
        }
        public async Task<IEnumerable<ProductGroup>> AllProductGroupsAsync()
        {
            return await _productGroupRepository.GetAllAsync();
        }

        public async Task<ProductGroupForAdminDto> GetAllProductGroupsAsync(int pageId = 1, string filterTitle = "")
        {
            return await _productGroupRepository.GetAllProductGroupsAsync(pageId, filterTitle);
        }

    }
}
