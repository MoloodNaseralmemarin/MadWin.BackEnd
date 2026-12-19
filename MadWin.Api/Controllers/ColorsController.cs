using MadWin.Api.Contracts;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MadWin.Api.Controllers;

/// <summary>
/// مدیریت رنگ‌های محصولات (جدول رنگ).
/// هر محصول حداکثر دو رنگ می‌تواند داشته باشد؛ آن قانون در کنترلر محصولات
/// اعمال می‌شود.
/// </summary>
[ApiController]
[Route("api/colors")]
public sealed class ColorsController : ControllerBase
{
    private readonly IColorRepository _colors;

    public ColorsController(IColorRepository colors) => _colors = colors;

    /// <summary>همهٔ رنگ‌ها (پنل مدیریت) یا فقط رنگ‌های فعال (فروشگاه).</summary>
    [HttpGet]
    [ProducesResponseType<List<ColorSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ColorSummaryDto>>> GetAll(
        [FromQuery] bool activeOnly = false,
        CancellationToken cancellationToken = default)
    {
        var items = activeOnly
            ? await _colors.GetActiveColorsAsync()
            : await _colors.GetAllColorsAsync();

        return Ok(items.Select(MapToSummary).ToList());
    }

    /// <summary>یک رنگ بر اساس شناسه.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ColorSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ColorSummaryDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var color = await _colors.GetColorByIdAsync(id);
        return color is null ? NotFound() : Ok(MapToSummary(color));
    }

    /// <summary>ایجاد رنگ جدید.</summary>
    [HttpPost]
    [ProducesResponseType<ColorSummaryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ColorSummaryDto>> Create(
        [FromBody] CreateColorRequest request,
        CancellationToken cancellationToken)
    {
        var color = new Color
        {
            Title = request.Title,
            HexCode = request.HexCode,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };

        await _colors.AddAsync(color);
        await _colors.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = color.Id }, MapToSummary(color));
    }

    /// <summary>ویرایش رنگ.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateColorRequest request,
        CancellationToken cancellationToken)
    {
        var color = await _colors.GetColorByIdAsync(id);
        if (color is null)
        {
            return NotFound();
        }

        // GetColorByIdAsync is no-tracking; attach the tracked copy to save changes.
        var tracked = await _colors.GetByIdAsync(id);
        if (tracked is null)
        {
            return NotFound();
        }

        tracked.Title = request.Title;
        tracked.HexCode = request.HexCode;
        tracked.DisplayOrder = request.DisplayOrder;
        tracked.IsActive = request.IsActive;

        _colors.Update(tracked);
        await _colors.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>فعال یا غیرفعال کردن رنگ.</summary>
    [HttpPatch("{id:guid}/active")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetActive(
        Guid id,
        [FromBody] SetColorActiveRequest request,
        CancellationToken cancellationToken)
    {
        var tracked = await _colors.GetByIdAsync(id);
        if (tracked is null || tracked.IsDelete)
        {
            return NotFound();
        }

        tracked.IsActive = request.IsActive;

        _colors.Update(tracked);
        await _colors.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>حذف نرم رنگ (در صورت استفاده در محصول مسدود می‌شود).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var color = await _colors.GetColorByIdAsync(id);
        if (color is null)
        {
            return NotFound();
        }

        if (await _colors.ColorInUseAsync(id))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "رنگ در استفاده است",
                Detail = "این رنگ روی محصولاتی تنظیم شده است. ابتدا آن محصولات را ویرایش کنید."
            });
        }

        await _colors.SoftDeleteColorAsync(id);
        await _colors.SaveChangesAsync();

        return NoContent();
    }

    private static ColorSummaryDto MapToSummary(Color c) => new(
        c.Id,
        c.Title,
        c.HexCode,
        c.DisplayOrder,
        c.IsActive);
}
