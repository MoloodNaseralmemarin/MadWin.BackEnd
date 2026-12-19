using System.ComponentModel.DataAnnotations;

namespace MadWin.Api.Contracts;

/// <summary>
/// قراردادهای رنگ‌های محصولات. هر محصول حداکثر دو رنگ می‌تواند داشته باشد.
/// </summary>

/// <summary>خلاصهٔ رنگ برای فهرست مدیریت و کارت محصول.</summary>
public sealed record ColorSummaryDto(
    Guid Id,
    string Title,
    string HexCode,
    int DisplayOrder,
    bool IsActive);

/// <summary>یک رنگ از زاویهٔ محصول: عنوان + کد HEX.</summary>
public sealed record ProductColorDto(
    Guid Id,
    string Title,
    string HexCode,
    int DisplayOrder);

/// <summary>تنظیم وضعیت فعال بودن رنگ.</summary>
public sealed record SetColorActiveRequest(bool IsActive);

public sealed record CreateColorRequest
{
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>کد HEX رنگ، مثال: #FFFFFF.</summary>
    [Required, StringLength(20)]
    [RegularExpression("^#(?:[0-9a-fA-F]{3}){1,2}$",
        ErrorMessage = "کد رنگ باید معتبر باشد، مثال: #FFFFFF")]
    public string HexCode { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed record UpdateColorRequest
{
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [RegularExpression("^#(?:[0-9a-fA-F]{3}){1,2}$",
        ErrorMessage = "کد رنگ باید معتبر باشد، مثال: #FFFFFF")]
    public string HexCode { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
