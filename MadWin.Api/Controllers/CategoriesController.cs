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

    public CategoriesController(ICategoryRepository categories) => _categories = categories;

    /// <summary>همهٔ دسته‌های فعال برای نمایش در منوی سایت.</summary>
    [HttpGet("menu")]
    [ProducesResponseType<List<CategoryTreeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoryTreeDto>>> GetMenu(CancellationToken cancellationToken)
    {
        var roots = await _categories.GetCategoriesForShowAsync();

        return Ok(roots.Select(MapToTree).ToList());
    }

    /// <summary>زیردسته‌های فعال یک دستهٔ والد برای نمایش در سایت.</summary>
    [HttpGet("{parentId:guid}/subcategories")]
    [ProducesResponseType<List<CategorySummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<CategorySummaryDto>>> GetSubCategoriesForShow(
        Guid parentId,
        CancellationToken cancellationToken)
    {
        var parent = await _categories.GetCategoryByCategoryIdAsync(parentId);
        if (parent is null)
        {
            return NotFound();
        }

        var items = await _categories.GetSubCategoriesForShowAsync(parentId);

        return Ok(items.Select(MapToSummary).ToList());
    }

    /// <summary>همهٔ دسته‌ها (برای پنل مدیریت).</summary>
    [HttpGet]
    [ProducesResponseType<List<CategoryTreeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoryTreeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _categories.GetAllCategoriesAsync();

        // ساخت درخت از فهرست مسطح
        var lookup = items.ToLookup(c => c.ParentId);
        var roots = items.Where(c => c.ParentId is null).Select(c => BuildTree(c, lookup)).ToList();

        return Ok(roots);
    }

    /// <summary>دسته‌های یک نوع خاص (آماده / سفارشی / لوازم جانبی).</summary>
    [HttpGet("kind/{kind:int}")]
    [ProducesResponseType<List<CategorySummaryDto>>(StatusCodes.Status200OK)]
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

        if (await _categories.GetCategoriesByKindAsync((int)request.Kind) is { } sameKind
            && sameKind.Any(c => c.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "عنوان دسته تکراری است",
                Detail = "دسته‌ای با این عنوان در همین نوع از دسته‌ها وجود دارد."
            });
        }

        var category = new Category
        {
            Kind = request.Kind,
            ParentId = request.ParentId,
            Title = request.Title,
            LatinTitle = request.LatinTitle,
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

        category.Title = request.Title;
        category.LatinTitle = request.LatinTitle;
        category.IsActive = request.IsActive;
        category.ShowInMenu = request.ShowInMenu;

        _categories.Update(category);
        await _categories.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>حذف نرم دسته (いくつかのカテゴリを一括).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var category = await _categories.GetCategoryByCategoryIdAsync(id);

        if (category is null)
        {
            return NotFound();
        }

        await _categories.SoftDeleteFromCategoryAsync([id]);
        await _categories.SaveChangesAsync();

        return NoContent();
    }

    private static CategorySummaryDto MapToSummary(Category c) => new(
        c.Id,
        c.Title,
        c.LatinTitle,
        c.Kind,
        c.ParentId,
        c.IsActive,
        c.ShowInMenu);

    private static CategoryTreeDto MapToTree(Category c) => new(
        c.Id,
        c.Title,
        c.LatinTitle,
        c.Kind,
        c.IsActive,
        c.ShowInMenu,
        c.Children.Select(MapToTree).ToList());

    private static CategoryTreeDto BuildTree(Category c, ILookup<Guid?, Category> lookup) => new(
        c.Id,
        c.Title,
        c.LatinTitle,
        c.Kind,
        c.IsActive,
        c.ShowInMenu,
        lookup[c.Id].Select(child => BuildTree(child, lookup)).ToList());
}
