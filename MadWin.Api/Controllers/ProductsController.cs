using MadWin.Api.Contracts;
using MadWin.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MadWin.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private const int MaxPageSize = 50;

    private readonly IProductRepository _products;

    public ProductsController(IProductRepository products) => _products = products;

    /// <summary>فهرست صفحه‌بندی‌شدهٔ محصولات فروشگاه.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<ProductSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ProductSummaryDto>>> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? q = null,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _products.GetQuery();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(p => p.Title != null && p.Title.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.CreateDate)
            .ThenByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductSummaryDto(
                p.Id,
                p.Title,
                p.Price,
                p.IsStatus,
                p.ProductGalleries
                    .Where(g => !g.IsDelete)
                    .OrderBy(g => g.ProductGalleryId)
                    .Select(g => g.FileName)
                    .FirstOrDefault()))
            .ToListAsync(cancellationToken);

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return Ok(new PagedResult<ProductSummaryDto>(items, page, pageSize, totalCount, totalPages));
    }

    /// <summary>جزئیات یک محصول همراه با گالری تصاویر.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProductDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailsDto>> GetProduct(int id, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetQuery()
            .Where(p => p.Id == id)
            .Select(p => new ProductDetailsDto(
                p.Id,
                p.Title,
                p.ShortDescription,
                p.FullDescription,
                p.Price,
                p.IsStatus,
                p.ProductGalleries
                    .Where(g => !g.IsDelete)
                    .OrderBy(g => g.ProductGalleryId)
                    .Select(g => new ProductImageDto(g.FileName, g.Title, g.Alt))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        return product is null ? NotFound() : Ok(product);
    }
}
