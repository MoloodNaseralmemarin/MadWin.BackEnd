using System.ComponentModel.DataAnnotations;

namespace MadWin.Application.DTOs.Categories;

/// <summary>
/// خروجی کامل یک دسته‌بندی برای پنل مدیریت.
/// </summary>
public class CategoryDto
{
    public Guid Id { get; set; }

    /// <summary>عنوان فارسی.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>عنوان لاتین.</summary>
    public string? LatinTitle { get; set; }

    /// <summary>نخ آدرس: /categories/{slug}.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>نوع دسته: ۱=آماده، ۲=سفارشی، ۳=ملزومات.</summary>
    public int Kind { get; set; }

    public string KindTitle { get; set; } = string.Empty;

    public Guid? ParentId { get; set; }

    public string? ParentTitle { get; set; }

    /// <summary>ترتیب نمایش صعودی.</summary>
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    /// <summary>نمایش در منوی فروشگاه.</summary>
    public bool ShowInMenu { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
