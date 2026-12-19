using MadWin.Api.Contracts;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MadWin.Api.Controllers;

/// <summary>
/// مدیریت برندهای محصولات (جدول برند).
/// </summary>
[ApiController]
[Route("api/brands")]
public sealed class BrandsController : ControllerBase
{
    private readonly IBrandRepository _brands;

    public BrandsController(IBrandRepository brands) => _brands = brands;

    /// <summary>همهٔ برندها (پنل مدیریت) یا فقط برندهای فعال (فروشگاه).</summary>
    [HttpGet]
    [ProducesResponseType<List<BrandSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BrandSummaryDto>>> GetAll(
        [FromQuery] bool activeOnly = false,
        CancellationToken cancellationToken = default)
    {
        var items = activeOnly
            ? await _brands.GetActiveBrandsAsync()
            : await _brands.GetAllBrandsAsync();

        return Ok(items.Select(MapToSummary).ToList());
    }

    /// <summary>یک برند بر اساس شناسه.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<BrandSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BrandSummaryDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var brand = await _brands.GetBrandByIdAsync(id);
        return brand is null ? NotFound() : Ok(MapToSummary(brand));
    }

    /// <summary>محصولات یک برند.</summary>
    [HttpGet("{id:guid}/products")]
    [ProducesResponseType<List<ProductListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<ProductListItemDto>>> GetProducts(
        Guid id,
        [FromServices] IProductRepository products,
        CancellationToken cancellationToken)
    {
        var brand = await _brands.GetBrandByIdAsync(id);
        if (brand is null)
        {
            return NotFound();
        }

        var items = await products.GetProductsByBrandAsync(id);
        return Ok(items.Select(MapToListItem).ToList());
    }

    /// <summary>ایجاد برند جدید.</summary>
    [HttpPost]
    [ProducesResponseType<BrandSummaryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BrandSummaryDto>> Create(
        [FromBody] CreateBrandRequest request,
        CancellationToken cancellationToken)
    {
        if (await _brands.SlugExistsAsync(request.Slug))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "اسلاگ تکراری است",
                Detail = "برند فعال دیگری با این اسلاگ وجود دارد. اسلاگ باید یکتا باشد."
            });
        }

        var brand = new Brand
        {
            Title = request.Title,
            LatinTitle = request.LatinTitle,
            Slug = request.Slug,
            LogoFileName = request.LogoFileName,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };

        await _brands.AddAsync(brand);
        await _brands.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = brand.Id }, MapToSummary(brand));
    }

    /// <summary>ویرایش برند.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateBrandRequest request,
        CancellationToken cancellationToken)
    {
        var brand = await _brands.GetBrandByIdAsync(id);
        if (brand is null)
        {
            return NotFound();
        }

        if (await _brands.SlugExistsAsync(request.Slug, id))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "اسلاگ تکراری است",
                Detail = "برند فعال دیگری با این اسلاگ وجود دارد. اسلاگ باید یکتا باشد."
            });
        }

        var tracked = await _brands.GetByIdAsync(id);
        if (tracked is null)
        {
            return NotFound();
        }

        tracked.Title = request.Title;
        tracked.LatinTitle = request.LatinTitle;
        tracked.Slug = request.Slug;
        tracked.LogoFileName = request.LogoFileName;
        tracked.DisplayOrder = request.DisplayOrder;
        tracked.IsActive = request.IsActive;

        _brands.Update(tracked);
        await _brands.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>فعال یا غیرفعال کردن برند.</summary>
    [HttpPatch("{id:guid}/active")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetActive(
        Guid id,
        [FromBody] SetBrandActiveRequest request,
        CancellationToken cancellationToken)
    {
        var tracked = await _brands.GetByIdAsync(id);
        if (tracked is null || tracked.IsDelete)
        {
            return NotFound();
        }

        tracked.IsActive = request.IsActive;

        _brands.Update(tracked);
        await _brands.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>حذف نرم برند (در صورت داشتن محصول مسدود می‌شود).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var brand = await _brands.GetBrandByIdAsync(id);
        if (brand is null)
        {
            return NotFound();
        }

        if (await _brands.HasProductsAsync(id))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "برند دارای محصول است",
                Detail = "برای حذف این برند ابتدا باید محصولات آن را ویرایش یا حذف کنید."
            });
        }

        await _brands.SoftDeleteBrandAsync(id);
        await _brands.SaveChangesAsync();

        return NoContent();
    }

    private static BrandSummaryDto MapToSummary(Brand b) => new(
        b.Id,
        b.Title,
        b.LatinTitle,
        b.Slug,
        b.LogoFileName,
        b.DisplayOrder,
        b.IsActive);

    private static ProductListItemDto MapToListItem(Product p) => new(
        p.Id,
        p.Title,
        p.Slug,
        p.Price,
        p.DiscountedPrice,
        p.MainImageFileName,
        p.IsAvailable,
        p.Category is null ? null : p.Category.Title,
        p.Category is null ? null : p.Category.Slug,
        p.Brand is null ? null : p.Brand.Title,
        p.ProductColors
            .Where(pc => pc.Color is not null)
            .Select(pc => new ProductColorDto(pc.Color.Id, pc.Color.Title, pc.Color.HexCode, pc.DisplayOrder))
            .ToList());
}
