using MadWin.Api.Contracts;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Enums;
using MadWin.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MadWin.Api.Controllers;

/// <summary>
/// مدیریت درخت دسته‌بندی محصولات (پرده آماده، سفارشی، لوازم جانبی).
/// </summary>
[ApiController]
[Route("api/categories")]
public sealed class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categories;
    private readonly IProductRepository _products;

    public CategoriesController(ICategoryRepository categories, IProductRepository products)
    {
        _categories = categories;
        _products = products;
    }

    /// <summary>
    /// منوی فروشگاه: فقط اسم و اسلاگ دسته‌های فعالِ نوع آماده (Kind = 1)،
    /// مرتب بر اساس DisplayOrder. این تنها خروجی عمومی است که فرانت‌اند برای
    /// منوی اصلی مصرف می‌کند.
    /// </summary>
    [HttpGet("menu")]
    [ProducesResponseType<List<CategoryMenuItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoryMenuItemDto>>> GetMenu(CancellationToken cancellationToken)
    {
        var roots = await _categories.GetCategoriesForShowAsync();

        var items = roots
            .Select(c => new CategoryMenuItemDto(c.Id, c.Title, c.Slug, c.DisplayOrder))
            .ToList();

        return Ok(items);
    }

    /// <summary>همهٔ دسته‌ها به‌صورت درخت (برای پنل مدیریت).</summary>
    [HttpGet]
    [ProducesResponseType<List<CategoryTreeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoryTreeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _categories.GetAllCategoriesAsync();

        // ساخت درخت از فهرست مسطح
        var lookup = items.ToLookup(c => c.ParentId);
        var roots = items
            .Where(c => c.ParentId is null)
            .Select(c => BuildTree(c, lookup))
            .ToList();

        return Ok(roots);
    }

    /// <summary>دسته‌های یک نوع خاص (آماده / سفارشی / لوازم جانبی).</summary>
    [HttpGet("kind/{kind:int}")]
    [ProducesResponseType<List<CategorySummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<CategorySummaryDto>>> GetByKind(
        int kind,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(CategoryKind), kind))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "نوع دسته نامعتبر است",
                Detail = $"مقادیر مجاز: {(int)CategoryKind.Ready} = آماده، {(int)CategoryKind.Custom} = سفارشی، {(int)CategoryKind.Accessory} = لوازم جانبی."
            });
        }

        var items = await _categories.GetCategoriesByKindAsync(kind);

        return Ok(items.Select(MapToSummary).ToList());
    }

    /// <summary>یک دسته بر اساس شناسه.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<CategorySummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategorySummaryDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var category = await _categories.GetCategoryByCategoryIdAsync(id);

        return category is null ? NotFound() : Ok(MapToSummary(category));
    }

    /// <summary>ایجاد دستهٔ جدید.</summary>
    [HttpPost]
    [ProducesResponseType<CategorySummaryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategorySummaryDto>> Create(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ParentId is not null)
        {
            var parent = await _categories.GetCategoryByCategoryIdAsync(request.ParentId.Value);
            if (parent is null)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "دستهٔ والد وجود ندارد",
                    Detail = "شناسهٔ والد ارسالی در سیستم یافت نشد."
                });
            }
        }

        if (await _categories.SlugExistsAsync(request.Slug))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "اسلاگ تکراری است",
                Detail = "دسته‌ای فعال با این اسلاگ وجود دارد. اسلاگ باید یکتا باشد."
            });
        }

        var category = new Category
        {
            Kind = request.Kind,
            ParentId = request.ParentId,
            Title = request.Title,
            LatinTitle = request.LatinTitle,
            Slug = request.Slug,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            ShowInMenu = request.ShowInMenu
        };

        await _categories.AddAsync(category);
        await _categories.SaveChangesAsync();

        var result = MapToSummary(category);

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
    }

    /// <summary>ویرایش دسته.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await _categories.GetCategoryByCategoryIdAsync(id);

        if (category is null)
        {
            return NotFound();
        }

        if (await _categories.SlugExistsAsync(request.Slug, id))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "اسلاگ تکراری است",
                Detail = "دسته‌ی فعال دیگری با این اسلاگ وجود دارد. اسلاگ باید یکتا باشد."
            });
        }

        var tracked = await _categories.GetByIdAsync(id);
        if (tracked is null)
        {
            return NotFound();
        }

        tracked.Title = request.Title;
        tracked.LatinTitle = request.LatinTitle;
        tracked.Slug = request.Slug;
        tracked.DisplayOrder = request.DisplayOrder;
        tracked.IsActive = request.IsActive;
        tracked.ShowInMenu = request.ShowInMenu;

        _categories.Update(tracked);
        await _categories.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>فعال یا غیرفعال کردن دسته.</summary>
    [HttpPatch("{id:guid}/active")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetActive(
        Guid id,
        [FromBody] SetCategoryActiveRequest request,
        CancellationToken cancellationToken)
    {
        var tracked = await _categories.GetByIdAsync(id);
        if (tracked is null || tracked.IsDelete)
        {
            return NotFound();
        }

        tracked.IsActive = request.IsActive;

        _categories.Update(tracked);
        await _categories.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>نمایش یا پنهان کردن دسته در منوی فروشگاه.</summary>
    [HttpPatch("{id:guid}/show-in-menu")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetShowInMenu(
        Guid id,
        [FromBody] SetCategoryShowInMenuRequest request,
        CancellationToken cancellationToken)
    {
        var tracked = await _categories.GetByIdAsync(id);
        if (tracked is null || tracked.IsDelete)
        {
            return NotFound();
        }

        tracked.ShowInMenu = request.ShowInMenu;

        _categories.Update(tracked);
        await _categories.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// حذف نرم دسته — در صورت داشتن زیردسته یا محصول فعال مسدود می‌شود.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var category = await _categories.GetCategoryByCategoryIdAsync(id);

        if (category is null)
        {
            return NotFound();
        }

        if (await _categories.HasActiveChildrenAsync(id))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "دسته دارای زیردسته است",
                Detail = "برای حذف این دسته ابتدا باید زیردسته‌های آن را حذف یا جابجا کنید."
            });
        }

        if (await _products.CategoryIsReferencedAsync(id))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "دسته دارای محصول است",
                Detail = "برای حذف این دسته ابتدا باید محصولات آن را حذف یا جابجا کنید."
            });
        }

        await _categories.SoftDeleteFromCategoryAsync([id]);
        await _categories.SaveChangesAsync();

        return NoContent();
    }

    private static string GetKindTitle(CategoryKind kind) => kind switch
    {
        CategoryKind.Ready => "آماده",
        CategoryKind.Custom => "سفارشی",
        CategoryKind.Accessory => "لوازم جانبی",
        _ => kind.ToString()
    };

    private static CategorySummaryDto MapToSummary(Category c) => new(
        c.Id,
        c.Title,
        c.LatinTitle,
        c.Slug,
        c.Kind,
        GetKindTitle(c.Kind),
        c.ParentId,
        null,
        c.DisplayOrder,
        c.IsActive,
        c.ShowInMenu);

    private static CategoryTreeDto BuildTree(Category c, ILookup<Guid?, Category> lookup) => new(
        c.Id,
        c.Title,
        c.LatinTitle,
        c.Slug,
        c.Kind,
        GetKindTitle(c.Kind),
        c.DisplayOrder,
        c.IsActive,
        c.ShowInMenu,
        lookup[c.Id].Select(child => BuildTree(child, lookup)).ToList());
}
