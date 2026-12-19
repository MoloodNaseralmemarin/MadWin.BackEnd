using MadWin.Api.Contracts;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MadWin.Api.Controllers;

/// <summary>
/// مدیریت محصولات فروشگاه: لیست عمومی، جزئیات محصول، و CRUD پنل مدیریت
/// همراه با رنگ‌ها (حداکثر دو رنگ)، برند، تصویر شاخص و گالری تصاویر.
/// </summary>
[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    /// <summary>حداکثر تعداد رنگ قابل ثبت برای هر محصول.</summary>
    private const int MaxColorsPerProduct = 2;

    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly IBrandRepository _brands;
    private readonly IColorRepository _colors;

    public ProductsController(
        IProductRepository products,
        ICategoryRepository categories,
        IBrandRepository brands,
        IColorRepository colors)
    {
        _products = products;
        _categories = categories;
        _brands = brands;
        _colors = colors;
    }

    /// <summary>
    /// فهرست محصولات فروشگاه: فقط محصول‌های موجود و فعال. فیلتر اختیاری
    /// بر اساس دسته یا برند.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<List<ProductListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductListItemDto>>> GetProducts(
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? brandId,
        CancellationToken cancellationToken)
    {
        var items = await _products.GetProductsForShowAsync(categoryId, brandId);
        return Ok(items.Select(MapToListItem).ToList());
    }

    /// <summary>محصولات تخفیف‌دار (پیشنهادهای ویژه).</summary>
    [HttpGet("discounted")]
    [ProducesResponseType<List<ProductListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductListItemDto>>> GetDiscounted(
        [FromQuery] int count = 8,
        CancellationToken cancellationToken = default)
    {
        var items = await _products.GetDiscountedProductsAsync(count);
        return Ok(items.Select(MapToListItem).ToList());
    }

    /// <summary>همهٔ محصولات برای پنل مدیریت (شامل ناموجودها).</summary>
    [HttpGet("admin")]
    [ProducesResponseType<List<ProductListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductListItemDto>>> GetAllForAdmin(CancellationToken cancellationToken)
    {
        var items = await _products.GetAllProductsAsync();
        return Ok(items.Select(MapToListItem).ToList());
    }

    /// <summary>جزئیات محصولِ فعال بر اساس اسلاگ (صفحهٔ محصول).</summary>
    [HttpGet("by-slug/{slug}")]
    [ProducesResponseType<ProductDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailDto>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var product = await _products.GetProductBySlugAsync(slug);
        return product is null ? NotFound() : Ok(MapToDetail(product));
    }

    /// <summary>جزئیات کامل یک محصول بر اساس شناسه (پنل مدیریت).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProductDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await _products.GetProductByIdAsync(id);
        return product is null ? NotFound() : Ok(MapToDetail(product));
    }

    /// <summary>گالری تصاویر یک محصول.</summary>
    [HttpGet("{id:guid}/galleries")]
    [ProducesResponseType<List<ProductGalleryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<ProductGalleryDto>>> GetGalleries(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await _products.GetProductByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        var galleries = await _products.GetGalleriesByProductIdAsync(id);
        return Ok(galleries.Select(MapToGallery).ToList());
    }

    /// <summary>افزودن یک تصویر به گالری محصول.</summary>
    [HttpPost("{id:guid}/galleries")]
    [ProducesResponseType<ProductGalleryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductGalleryDto>> AddGallery(
        Guid id,
        [FromBody] AddProductGalleryRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _products.GetProductByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        var gallery = new ProductGallery
        {
            ProductId = id,
            FileName = request.FileName,
            Title = request.Title ?? string.Empty,
            Alt = request.Alt ?? string.Empty,
            DisplayOrder = request.DisplayOrder
        };

        await _products.AddGalleryAsync(gallery);
        await _products.SaveChangesAsync();

        return CreatedAtAction(nameof(GetGalleries), new { id }, MapToGallery(gallery));
    }

    /// <summary>حذف نرم یک تصویر از گالری محصول.</summary>
    [HttpDelete("{id:guid}/galleries/{galleryId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteGallery(
        Guid id,
        Guid galleryId,
        CancellationToken cancellationToken)
    {
        var gallery = await _products.GetGalleryByIdAsync(galleryId);
        if (gallery is null || gallery.ProductId != id)
        {
            return NotFound();
        }

        await _products.SoftDeleteGalleryAsync(galleryId);
        await _products.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>ایجاد محصول جدید.</summary>
    [HttpPost]
    [ProducesResponseType<ProductDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDetailDto>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var category = await _categories.GetCategoryByCategoryIdAsync(request.CategoryId);
        if (category is null)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "دسته‌بندی وجود ندارد",
                Detail = "شناسهٔ دسته‌بندی ارسالی در سیستم یافت نشد."
            });
        }

        if (request.BrandId is not null)
        {
            var brand = await _brands.GetBrandByIdAsync(request.BrandId.Value);
            if (brand is null)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "برند وجود ندارد",
                    Detail = "شناسهٔ برند ارسالی در سیستم یافت نشد."
                });
            }
        }

        var colorIds = request.ColorIds.Distinct().ToList();
        if (colorIds.Count > MaxColorsPerProduct)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "تعداد رنگ نامعتبر است",
                Detail = $"هر محصول حداکثر می‌تواند {MaxColorsPerProduct} رنگ داشته باشد."
            });
        }

        var slug = request.Slug;
        if (!string.IsNullOrWhiteSpace(slug) && await _products.SlugExistsAsync(slug))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "اسلاگ تکراری است",
                Detail = "محصول فعال دیگری با این اسلاگ وجود دارد."
            });
        }

        var colors = colorIds.Count == 0
            ? new List<Color>()
            : await _colors.GetColorsByIdsAsync(colorIds);
        if (colors.Count != colorIds.Count)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "رنگ نامعتبر",
                Detail = "یکی از شناسه‌های رنگ ارسالی فعال یا موجود نیست."
            });
        }

        var product = new Product
        {
            CategoryId = request.CategoryId,
            BrandId = request.BrandId,
            Title = request.Title,
            ShortDescription = request.ShortDescription,
            FullDescription = request.FullDescription,
            Price = request.Price,
            DiscountedPrice = request.DiscountedPrice,
            Slug = slug,
            MainImageFileName = request.MainImageFileName,
            Tags = request.Tags,
            IsAvailable = request.IsAvailable
        };

        // ProductColor.ProductId is set from the generated product id.
        product.ProductColors = colors
            .Select((c, index) => new ProductColor
            {
                ProductId = product.Id,
                ColorId = c.Id,
                DisplayOrder = index + 1
            })
            .ToList();

        await _products.AddAsync(product);
        await _products.AddPriceHistoryAsync(product.Id, request.Price, null, "ایجاد محصول");
        await _products.SaveChangesAsync();

        var result = await _products.GetProductByIdAsync(product.Id);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, MapToDetail(result!));
    }

    /// <summary>ویرایش محصول. در صورت تغییر قیمت پایه، سابقهٔ قیمت ثبت می‌شود.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _products.GetTrackedProductForUpdateAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        var category = await _categories.GetCategoryByCategoryIdAsync(request.CategoryId);
        if (category is null)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "دسته‌بندی وجود ندارد",
                Detail = "شناسهٔ دسته‌بندی ارسالی در سیستم یافت نشد."
            });
        }

        if (request.BrandId is not null)
        {
            var brand = await _brands.GetBrandByIdAsync(request.BrandId.Value);
            if (brand is null)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "برند وجود ندارد",
                    Detail = "شناسهٔ برند ارسالی در سیستم یافت نشد."
                });
            }
        }

        var colorIds = request.ColorIds.Distinct().ToList();
        if (colorIds.Count > MaxColorsPerProduct)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "تعداد رنگ نامعتبر است",
                Detail = $"هر محصول حداکثر می‌تواند {MaxColorsPerProduct} رنگ داشته باشد."
            });
        }

        if (!string.IsNullOrWhiteSpace(request.Slug) && await _products.SlugExistsAsync(request.Slug, id))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "اسلاگ تکراری است",
                Detail = "محصول فعال دیگری با این اسلاگ وجود دارد."
            });
        }

        var colors = colorIds.Count == 0
            ? new List<Color>()
            : await _colors.GetColorsByIdsAsync(colorIds);
        if (colors.Count != colorIds.Count)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "رنگ نامعتبر",
                Detail = "یکی از شناسه‌های رنگ ارسالی فعال یا موجود نیست."
            });
        }

        var oldPrice = product.Price;

        product.CategoryId = request.CategoryId;
        product.BrandId = request.BrandId;
        product.Title = request.Title;
        product.ShortDescription = request.ShortDescription;
        product.FullDescription = request.FullDescription;
        product.Price = request.Price;
        product.DiscountedPrice = request.DiscountedPrice;
        product.Slug = request.Slug;
        product.MainImageFileName = request.MainImageFileName;
        product.Tags = request.Tags;
        product.IsAvailable = request.IsAvailable;

        // جابجایی رنگ‌ها: رکوردهای واسط پاک و دوباره ساخته می‌شوند.
        product.ProductColors.Clear();
        foreach (var color in colors)
        {
            product.ProductColors.Add(new ProductColor
            {
                ProductId = product.Id,
                ColorId = color.Id,
                DisplayOrder = product.ProductColors.Count + 1
            });
        }

        // ثبت سابقهٔ قیمت فقط در صورت تغییر قیمت پایه.
        if (oldPrice != request.Price)
        {
            await _products.AddPriceHistoryAsync(product.Id, request.Price, oldPrice, "ویرایش محصول");
        }

        _products.Update(product);
        await _products.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>موجود یا ناموجود کردن محصول.</summary>
    [HttpPatch("{id:guid}/availability")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetAvailability(
        Guid id,
        [FromBody] SetProductAvailabilityRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _products.GetTrackedProductForUpdateAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        product.IsAvailable = request.IsAvailable;

        _products.Update(product);
        await _products.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>حذف نرم محصول.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var product = await _products.GetProductByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        await _products.SoftDeleteProductAsync(id);
        await _products.SaveChangesAsync();

        return NoContent();
    }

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
            .OrderBy(pc => pc.DisplayOrder)
            .Select(pc => new ProductColorDto(pc.Color.Id, pc.Color.Title, pc.Color.HexCode, pc.DisplayOrder))
            .ToList());

    private static ProductDetailDto MapToDetail(Product p) => new(
        p.Id,
        p.Title,
        p.Slug,
        p.ShortDescription,
        p.FullDescription,
        p.Price,
        p.DiscountedPrice,
        p.MainImageFileName,
        p.Tags,
        p.IsAvailable,
        p.CategoryId,
        p.Category is null ? null : p.Category.Title,
        p.Category is null ? null : p.Category.Slug,
        p.BrandId,
        p.Brand is null ? null : p.Brand.Title,
        p.ProductColors
            .Where(pc => pc.Color is not null)
            .OrderBy(pc => pc.DisplayOrder)
            .Select(pc => new ProductColorDto(pc.Color.Id, pc.Color.Title, pc.Color.HexCode, pc.DisplayOrder))
            .ToList(),
        p.ProductGalleries
            .Where(g => !g.IsDelete)
            .OrderBy(g => g.DisplayOrder)
            .Select(MapToGallery)
            .ToList());

    private static ProductGalleryDto MapToGallery(ProductGallery g) => new(
        g.Id,
        g.FileName,
        g.Title,
        g.Alt,
        g.DisplayOrder);
}
