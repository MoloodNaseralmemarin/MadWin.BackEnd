using MadWin.Application.Services;
using MadWin.Domain.DTOs.ProductGroups;
using MadWin.Domain.DTOs.Products;
using MadWin.Domain.Entities.CommissionRates;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using MadWin.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadWin.Infrastructure.Repositories
{
    public class ProductGroupRepository : GenericRepository<Category>, IProductGroupRepository
    {
        private readonly MadWinDBContext _context;
        public ProductGroupRepository(MadWinDBContext context) : base(context)
        {
            _context = context;
        }

        //public async Task<ProductGroupForAdminDto> GetAllProductGroupsAsync(int pageId = 1, string filterTitle = "")
        //{
        //    IQueryable<Category> result = GetQuery()
        //        .IgnoreQueryFilters()
        //        .Where(pg => !pg.IsDelete);

        //    if (!string.IsNullOrEmpty(filterTitle))
        //    {
        //        result = result.Where(u => u.Title.Contains(filterTitle));
        //    }

        //    int take = 10;
        //    int skip = (pageId - 1) * take;

        //    var list = new ProductGroupForAdminDto
        //    {
        //        CurrentPage = pageId,
        //        CountPage = (int)Math.Ceiling(result.Count() / (double)take),
        //        ProductGroups = await result
        //            .OrderBy(pg => pg.Id)
        //            .Skip(skip)
        //            .Take(take)
        //            .Select(pg => new ProductGroupItemForAdminDto
        //            {
        //                Id = pg.Id,
        //                Title=pg.Title,
        //                ParentId = pg.ParentId
        //            })
        //            .ToListAsync()
        //    };
        //    return list;
        //}

    }
}
