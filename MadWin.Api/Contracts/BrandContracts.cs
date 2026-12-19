using System.ComponentModel.DataAnnotations;

namespace MadWin.Api.Contracts;

/// <summary>
/// قراردادهای برند محصولات.
/// </summary>

/// <summary>خلاصهٔ برند برای فهرست مدیریت و فروشگاه.</summary>
public sealed record BrandSummaryDto(
    Guid Id,
    string Title,
    string? LatinTitle,
    string Slug,
    string? LogoFileName,
    int DisplayOrder,
    bool IsActive);

/// <summary>تنظیم وضعیت فعال بودن برند.</summary>
public sealed record SetBrandActiveRequest(bool IsActive);

public sealed record CreateBrandRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? LatinTitle { get; set; }

    /// <summary>نخ آدرس برند: فقط حروف کوچک لاتین، عدد و خط تیره.</summary>
    [Required, StringLength(250)]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "اسلاگ فقط باید شامل حروف کوچک لاتین، عدد و خط تیره باشد.")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(300)]
    public string? LogoFileName { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed record UpdateBrandRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? LatinTitle { get; set; }

    [Required, StringLength(250)]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "اسلاگ فقط باید شامل حروف کوچک لاتین، عدد و خط تیره باشد.")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(300)]
    public string? LogoFileName { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
