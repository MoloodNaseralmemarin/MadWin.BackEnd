using MadWin.Api.Contracts;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MadWin.Api.Controllers;

/// <summary>
/// Ù…Ø¯ÛŒØ±ÛŒØª Ù…Ø­ØµÙˆÙ„Ø§Øª ÙØ±ÙˆØ´Ú¯Ø§Ù‡: Ù„ÛŒØ³Øª Ø¹Ù…ÙˆÙ…ÛŒØŒ Ø¬Ø²Ø¦ÛŒØ§Øª Ù…Ø­ØµÙˆÙ„ØŒ Ùˆ CRUD Ù¾Ù†Ù„ Ù…Ø¯ÛŒØ±ÛŒØª
/// Ù‡Ù…Ø±Ø§Ù‡ Ø¨Ø§ Ø±Ù†Ú¯â€ŒÙ‡Ø§ (Ø­Ø¯Ø§Ú©Ø«Ø± Ø¯Ùˆ Ø±Ù†Ú¯)ØŒ Ø¨Ø±Ù†Ø¯ØŒ ØªØµÙˆÛŒØ± Ø´Ø§Ø®Øµ Ùˆ Ú¯Ø§Ù„Ø±ÛŒ ØªØµØ§ÙˆÛŒØ±.
/// </summary>
[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    /// <summary>Ø­Ø¯Ø§Ú©Ø«Ø± ØªØ¹Ø¯Ø§Ø¯ Ø±Ù†Ú¯ Ù‚Ø§Ø¨Ù„ Ø«Ø¨Øª Ø¨Ø±Ø§ÛŒ Ù‡Ø± Ù…Ø­ØµÙˆÙ„.</summary>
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
    /// ÙÙ‡Ø±Ø³Øª Ù…Ø­ØµÙˆÙ„Ø§Øª ÙØ±ÙˆØ´Ú¯Ø§Ù‡: ÙÙ‚Ø· Ù…Ø­ØµÙˆÙ„â€ŒÙ‡Ø§ÛŒ Ù…ÙˆØ¬ÙˆØ¯ Ùˆ ÙØ¹Ø§Ù„. ÙÛŒÙ„ØªØ± Ø§Ø®ØªÛŒØ§Ø±ÛŒ
    /// Ø¨Ø± Ø§Ø³Ø§Ø³ Ø¯Ø³ØªÙ‡ ÛŒØ§ Ø¨Ø±Ù†Ø¯.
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

    /// <summary>Ù…Ø­ØµÙˆÙ„Ø§Øª ØªØ®ÙÛŒÙâ€ŒØ¯Ø§Ø± (Ù¾ÛŒØ´Ù†Ù‡Ø§Ø¯Ù‡Ø§ÛŒ ÙˆÛŒÚ˜Ù‡).</summary>
    [HttpGet("discounted")]
    [ProducesResponseType<List<ProductListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductListItemDto>>> GetDiscounted(
        [FromQuery] int count = 8,
        CancellationToken cancellationToken = default)
    {
        var items = await _products.GetDiscountedProductsAsync(count);
        return Ok(items.Select(MapToListItem).ToList());
    }

    /// <summary>Ù‡Ù…Ù‡Ù” Ù…Ø­ØµÙˆÙ„Ø§Øª Ø¨Ø±Ø§ÛŒ Ù¾Ù†Ù„ Ù…Ø¯ÛŒØ±ÛŒØª (Ø´Ø§Ù…Ù„ Ù†Ø§Ù…ÙˆØ¬ÙˆØ¯Ù‡Ø§).</summary>
    [HttpGet("admin")]
    [ProducesResponseType<List<ProductListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductListItemDto>>> GetAllForAdmin(CancellationToken cancellationToken)
    {
        var items = await _products.GetAllProductsAsync();
        return Ok(items.Select(MapToListItem).ToList());
    }

    /// <summary>Ø¬Ø²Ø¦ÛŒØ§Øª Ù…Ø­ØµÙˆÙ„Ù ÙØ¹Ø§Ù„ Ø¨Ø± Ø§Ø³Ø§Ø³ Ø§Ø³Ù„Ø§Ú¯ (ØµÙØ­Ù‡Ù” Ù…Ø­ØµÙˆÙ„).</summary>
    [HttpGet("by-slug/{slug}")]
    [ProducesResponseType<ProductDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailDto>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var product = await _products.GetProductBySlugAsync(slug);
        return product is null ? NotFound() : Ok(MapToDetail(product));
    }

    /// <summary>Ø¬Ø²Ø¦ÛŒØ§Øª Ú©Ø§Ù…Ù„ ÛŒÚ© Ù…Ø­ØµÙˆÙ„ Ø¨Ø± Ø§Ø³Ø§Ø³ Ø´Ù†Ø§Ø³Ù‡ (Ù¾Ù†Ù„ Ù…Ø¯ÛŒØ±ÛŒØª).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProductDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await _products.GetProductByIdAsync(id);
        return product is null ? NotFound() : Ok(MapToDetail(product));
    }

    /// <summary>Ú¯Ø§Ù„Ø±ÛŒ ØªØµØ§ÙˆÛŒØ± ÛŒÚ© Ù…Ø­ØµÙˆÙ„.</summary>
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

    /// <summary>Ø§ÙØ²ÙˆØ¯Ù† ÛŒÚ© ØªØµÙˆÛŒØ± Ø¨Ù‡ Ú¯Ø§Ù„Ø±ÛŒ Ù…Ø­ØµÙˆÙ„.</summary>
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

    /// <summary>Ø­Ø°Ù Ù†Ø±Ù… ÛŒÚ© ØªØµÙˆÛŒØ± Ø§Ø² Ú¯Ø§Ù„Ø±ÛŒ Ù…Ø­ØµÙˆÙ„.</summary>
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

    /// <summary>Ø§ÛŒØ¬Ø§Ø¯ Ù…Ø­ØµÙˆÙ„ Ø¬Ø¯ÛŒØ¯.</summary>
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
                Title = "Ø¯Ø³ØªÙ‡â€ŒØ¨Ù†Ø¯ÛŒ ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯",
                Detail = "Ø´Ù†Ø§Ø³Ù‡Ù” Ø¯Ø³ØªÙ‡â€ŒØ¨Ù†Ø¯ÛŒ Ø§Ø±Ø³Ø§Ù„ÛŒ Ø¯Ø± Ø³ÛŒØ³ØªÙ… ÛŒØ§ÙØª Ù†Ø´Ø¯."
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
                    Title = "Ø¨Ø±Ù†Ø¯ ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯",
                    Detail = "Ø´Ù†Ø§Ø³Ù‡Ù” Ø¨Ø±Ù†Ø¯ Ø§Ø±Ø³Ø§Ù„ÛŒ Ø¯Ø± Ø³ÛŒØ³ØªÙ… ÛŒØ§ÙØª Ù†Ø´Ø¯."
                });
            }
        }

        var colorIds = request.ColorIds.Distinct().ToList();
        if (colorIds.Count > MaxColorsPerProduct)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "ØªØ¹Ø¯Ø§Ø¯ Ø±Ù†Ú¯ Ù†Ø§Ù…Ø¹ØªØ¨Ø± Ø§Ø³Øª",
                Detail = $"Ù‡Ø± Ù…Ø­ØµÙˆÙ„ Ø­Ø¯Ø§Ú©Ø«Ø± Ù…ÛŒâ€ŒØªÙˆØ§Ù†Ø¯ {MaxColorsPerProduct} Ø±Ù†Ú¯ Ø¯Ø§Ø´ØªÙ‡ Ø¨Ø§Ø´Ø¯."
            });
        }

        var slug = request.Slug;
        if (!string.IsNullOrWhiteSpace(slug) && await _products.SlugExistsAsync(slug))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Ø§Ø³Ù„Ø§Ú¯ ØªÚ©Ø±Ø§Ø±ÛŒ Ø§Ø³Øª",
                Detail = "Ù…Ø­ØµÙˆÙ„ ÙØ¹Ø§Ù„ Ø¯ÛŒÚ¯Ø±ÛŒ Ø¨Ø§ Ø§ÛŒÙ† Ø§Ø³Ù„Ø§Ú¯ ÙˆØ¬ÙˆØ¯ Ø¯Ø§Ø±Ø¯."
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
                Title = "Ø±Ù†Ú¯ Ù†Ø§Ù…Ø¹ØªØ¨Ø±",
                Detail = "ÛŒÚ©ÛŒ Ø§Ø² Ø´Ù†Ø§Ø³Ù‡â€ŒÙ‡Ø§ÛŒ Ø±Ù†Ú¯ Ø§Ø±Ø³Ø§Ù„ÛŒ ÙØ¹Ø§Ù„ ÛŒØ§ Ù…ÙˆØ¬ÙˆØ¯ Ù†ÛŒØ³Øª."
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
        await _products.AddPriceHistoryAsync(product.Id, request.Price, null, "Ø§ÛŒØ¬Ø§Ø¯ Ù…Ø­ØµÙˆÙ„");
        await _products.SaveChangesAsync();

        var result = await _products.GetProductByIdAsync(product.Id);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, MapToDetail(result!));
    }

    /// <summary>ÙˆÛŒØ±Ø§ÛŒØ´ Ù…Ø­ØµÙˆÙ„. Ø¯Ø± ØµÙˆØ±Øª ØªØºÛŒÛŒØ± Ù‚ÛŒÙ…Øª Ù¾Ø§ÛŒÙ‡ØŒ Ø³Ø§Ø¨Ù‚Ù‡Ù” Ù‚ÛŒÙ…Øª Ø«Ø¨Øª Ù…ÛŒâ€ŒØ´ÙˆØ¯.</summary>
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
                Title = "Ø¯Ø³ØªÙ‡â€ŒØ¨Ù†Ø¯ÛŒ ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯",
                Detail = "Ø´Ù†Ø§Ø³Ù‡Ù” Ø¯Ø³ØªÙ‡â€ŒØ¨Ù†Ø¯ÛŒ Ø§Ø±Ø³Ø§Ù„ÛŒ Ø¯Ø± Ø³ÛŒØ³ØªÙ… ÛŒØ§ÙØª Ù†Ø´Ø¯."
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
                    Title = "Ø¨Ø±Ù†Ø¯ ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯",
                    Detail = "Ø´Ù†Ø§Ø³Ù‡Ù” Ø¨Ø±Ù†Ø¯ Ø§Ø±Ø³Ø§Ù„ÛŒ Ø¯Ø± Ø³ÛŒØ³ØªÙ… ÛŒØ§ÙØª Ù†Ø´Ø¯."
                });
            }
        }

        var colorIds = request.ColorIds.Distinct().ToList();
        if (colorIds.Count > MaxColorsPerProduct)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "ØªØ¹Ø¯Ø§Ø¯ Ø±Ù†Ú¯ Ù†Ø§Ù…Ø¹ØªØ¨Ø± Ø§Ø³Øª",
                Detail = $"Ù‡Ø± Ù…Ø­ØµÙˆÙ„ Ø­Ø¯Ø§Ú©Ø«Ø± Ù…ÛŒâ€ŒØªÙˆØ§Ù†Ø¯ {MaxColorsPerProduct} Ø±Ù†Ú¯ Ø¯Ø§Ø´ØªÙ‡ Ø¨Ø§Ø´Ø¯."
            });
        }

        if (!string.IsNullOrWhiteSpace(request.Slug) && await _products.SlugExistsAsync(request.Slug, id))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Ø§Ø³Ù„Ø§Ú¯ ØªÚ©Ø±Ø§Ø±ÛŒ Ø§Ø³Øª",
                Detail = "Ù…Ø­ØµÙˆÙ„ ÙØ¹Ø§Ù„ Ø¯ÛŒÚ¯Ø±ÛŒ Ø¨Ø§ Ø§ÛŒÙ† Ø§Ø³Ù„Ø§Ú¯ ÙˆØ¬ÙˆØ¯ Ø¯Ø§Ø±Ø¯."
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
                Title = "Ø±Ù†Ú¯ Ù†Ø§Ù…Ø¹ØªØ¨Ø±",
                Detail = "ÛŒÚ©ÛŒ Ø§Ø² Ø´Ù†Ø§Ø³Ù‡â€ŒÙ‡Ø§ÛŒ Ø±Ù†Ú¯ Ø§Ø±Ø³Ø§Ù„ÛŒ ÙØ¹Ø§Ù„ ÛŒØ§ Ù…ÙˆØ¬ÙˆØ¯ Ù†ÛŒØ³Øª."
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

        // Ø¬Ø§Ø¨Ø¬Ø§ÛŒÛŒ Ø±Ù†Ú¯â€ŒÙ‡Ø§: Ø±Ú©ÙˆØ±Ø¯Ù‡Ø§ÛŒ ÙˆØ§Ø³Ø· Ù¾Ø§Ú© Ùˆ Ø¯ÙˆØ¨Ø§Ø±Ù‡ Ø³Ø§Ø®ØªÙ‡ Ù…ÛŒâ€ŒØ´ÙˆÙ†Ø¯.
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

        // Ø«Ø¨Øª Ø³Ø§Ø¨Ù‚Ù‡Ù” Ù‚ÛŒÙ…Øª ÙÙ‚Ø· Ø¯Ø± ØµÙˆØ±Øª ØªØºÛŒÛŒØ± Ù‚ÛŒÙ…Øª Ù¾Ø§ÛŒÙ‡.
        if (oldPrice != request.Price)
        {
            await _products.AddPriceHistoryAsync(product.Id, request.Price, oldPrice, "ÙˆÛŒØ±Ø§ÛŒØ´ Ù…Ø­ØµÙˆÙ„");
        }

        _products.Update(product);
        await _products.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Ù…ÙˆØ¬ÙˆØ¯ ÛŒØ§ Ù†Ø§Ù…ÙˆØ¬ÙˆØ¯ Ú©Ø±Ø¯Ù† Ù…Ø­ØµÙˆÙ„.</summary>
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

    /// <summary>Ø­Ø°Ù Ù†Ø±Ù… Ù…Ø­ØµÙˆÙ„.</summary>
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
            .ToList(),
        p.ProductGalleries
            .Where(g => !g.IsDelete)
            .OrderBy(g => g.DisplayOrder)
            .Select(MapToGallery)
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
