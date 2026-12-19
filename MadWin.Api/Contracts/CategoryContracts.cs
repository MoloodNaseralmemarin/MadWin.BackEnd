using System.ComponentModel.DataAnnotations;
using MadWin.Domain.Enums;

namespace MadWin.Api.Contracts;

/// <summary>
/// قراردادهای دسته‌بندی‌ها. کلید اصلی موجودیت‌ها Guid است و اسلاگ
/// برای مسیر /categories/{slug} در فرانت‌اند استفاده می‌شود.
/// </summary>

/// <summary>آیتم منوی فروشگاه — فقط اسم و اسلاگ، بدون جزئیات مدیریت.</summary>
public sealed record CategoryMenuItemDto(
    Guid Id,
    string Title,
    string Slug,
    int DisplayOrder);

/// <summary>خلاصهٔ یک دسته برای فهرست‌های مدیریت.</summary>
public sealed record CategorySummaryDto(
    Guid Id,
    string Title,
    string? LatinTitle,
    string Slug,
    CategoryKind Kind,
    string KindTitle,
    Guid? ParentId,
    string? ParentTitle,
    int DisplayOrder,
    bool IsActive,
    bool ShowInMenu);

/// <summary>درخت دسته‌بندی برای نمایش سلسله‌مراتبی در پنل مدیریت.</summary>
public sealed record CategoryTreeDto(
    Guid Id,
    string Title,
    string? LatinTitle,
    string Slug,
    CategoryKind Kind,
    string KindTitle,
    int DisplayOrder,
    bool IsActive,
    bool ShowInMenu,
    IReadOnlyList<CategoryTreeDto> Children);

/// <summary>تنظیم وضعیت فعال بودن دسته.</summary>
public sealed record SetCategoryActiveRequest(bool IsActive);

/// <summary>تنظیم نمایش در منوی فروشگاه.</summary>
public sealed record SetCategoryShowInMenuRequest(bool ShowInMenu);

public sealed record CreateCategoryRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? LatinTitle { get; set; }

    /// <summary>نخ آدرس: فقط حروف کوچک لاتین، عدد و خط تیره.</summary>
    [Required, StringLength(250)]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "اسلاگ فقط باید شامل حروف کوچک لاتین، عدد و خط تیره باشد.")]
    public string Slug { get; set; } = string.Empty;

    public CategoryKind Kind { get; set; } = CategoryKind.Ready;

    public Guid? ParentId { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public bool ShowInMenu { get; set; } = true;
}

public sealed record UpdateCategoryRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? LatinTitle { get; set; }

    [Required, StringLength(250)]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "اسلاگ فقط باید شامل حروف کوچک لاتین، عدد و خط تیره باشد.")]
    public string Slug { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public bool ShowInMenu { get; set; }
}
