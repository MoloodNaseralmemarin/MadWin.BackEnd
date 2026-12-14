using MadWin.Domain.Enums;

namespace MadWin.Api.Contracts;

/// <summary>
/// قراردادهای دسته‌بندی‌ها. ایجاد/ویرایش با Guid کار می‌کند چون
/// کلید اصلی موجودیت‌ها در لایهٔ Domain به Guid تغییر یافته است.
/// </summary>

public sealed record CategorySummaryDto(
    Guid Id,
    string Title,
    string? LatinTitle,
    CategoryKind Kind,
    Guid? ParentId,
    bool IsActive,
    bool ShowInMenu);

public sealed record CategoryTreeDto(
    Guid Id,
    string Title,
    string? LatinTitle,
    CategoryKind Kind,
    bool IsActive,
    bool ShowInMenu,
    IReadOnlyList<CategoryTreeDto> Children);

public sealed record CreateCategoryRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? LatinTitle { get; set; }

    public CategoryKind Kind { get; set; }

    public Guid? ParentId { get; set; }

    public bool IsActive { get; set; } = true;

    public bool ShowInMenu { get; set; } = false;
}

public sealed record UpdateCategoryRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? LatinTitle { get; set; }

    public bool IsActive { get; set; }

    public bool ShowInMenu { get; set; }
}
