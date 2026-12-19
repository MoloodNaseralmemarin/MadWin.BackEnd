using System.ComponentModel.DataAnnotations;

namespace MadWin.Api.Contracts;

/// <summary>
/// قراردادهای محصولات: لیست فروشگاه، جزئیات محصول و درخواست‌های پنل مدیریت.
/// </summary>

/// <summary>یک تصویر از گالری محصول.</summary>
public sealed record ProductGalleryDto(
    Guid Id,
    string FileName,
    string? Title,
    string? Alt,
    int DisplayOrder);

/// <summary>کارت محصول در فهرست فروشگاه — فقط فیلدهای لازم نمایش.</summary>
/// <remarks>
/// گالری (به‌صورت خلاصه) برای پیش‌نمایش تصاویر روی کارت ارسال می‌شود: تصویر
/// شاخص اصلی و چند تصویر کوچک کنار آن که با هاور شدن جایگزین می‌شوند.
/// </remarks>
public sealed record ProductListItemDto(
    Guid Id,
    string Title,
    string? Slug,
    decimal Price,
    decimal? DiscountedPrice,
    string? MainImageFileName,
    bool IsAvailable,
    string? CategoryTitle,
    string? CategorySlug,
    string? BrandTitle,
    IReadOnlyList<ProductColorDto> Colors,
    IReadOnlyList<ProductGalleryDto> Galleries);

/// <summary>جزئیات کامل محصول برای صفحهٔ محصول و ویرایش مدیریت.</summary>
public sealed record ProductDetailDto(
    Guid Id,
    string Title,
    string? Slug,
    string? ShortDescription,
    string? FullDescription,
    decimal Price,
    decimal? DiscountedPrice,
    string? MainImageFileName,
    string? Tags,
    bool IsAvailable,
    Guid CategoryId,
    string? CategoryTitle,
    string? CategorySlug,
    Guid? BrandId,
    string? BrandTitle,
    IReadOnlyList<ProductColorDto> Colors,
    IReadOnlyList<ProductGalleryDto> Galleries);

/// <summary>تنظیم موجود/ناموجود بودن محصول.</summary>
public sealed record SetProductAvailabilityRequest(bool IsAvailable);

public sealed record CreateProductRequest
{
    [Required]
    public Guid CategoryId { get; set; }

    public Guid? BrandId { get; set; }

    [Required, StringLength(300)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ShortDescription { get; set; }

    [StringLength(4000)]
    public string? FullDescription { get; set; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "قیمت باید مقداری غیرمنفی باشد.")]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "قیمت با تخفیف باید مقداری غیرمنفی باشد.")]
    public decimal? DiscountedPrice { get; set; }

    /// <summary>نخ آدرس محصول در فروشگاه (اختیاری، در صورت خالی بودن از Id استفاده می‌شود).</summary>
    [StringLength(250)]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "اسلاگ فقط باید شامل حروف کوچک لاتین، عدد و خط تیره باشد.")]
    public string? Slug { get; set; }

    [StringLength(300)]
    public string? MainImageFileName { get; set; }

    [StringLength(300)]
    public string? Tags { get; set; }

    public bool IsAvailable { get; set; } = true;

    /// <summary>رنگ‌های محصول — حداکثر دو رنگ.</summary>
    public List<Guid> ColorIds { get; set; } = new();
}

public sealed record UpdateProductRequest
{
    [Required]
    public Guid CategoryId { get; set; }

    public Guid? BrandId { get; set; }

    [Required, StringLength(300)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ShortDescription { get; set; }

    [StringLength(4000)]
    public string? FullDescription { get; set; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "قیمت باید مقداری غیرمنفی باشد.")]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "قیمت با تخفیف باید مقداری غیرمنفی باشد.")]
    public decimal? DiscountedPrice { get; set; }

    [StringLength(250)]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "اسلاگ فقط باید شامل حروف کوچک لاتین، عدد و خط تیره باشد.")]
    public string? Slug { get; set; }

    [StringLength(100)]
    public string? Size { get; set; }

    [StringLength(300)]
    public string? MainImageFileName { get; set; }

    [StringLength(300)]
    public string? Tags { get; set; }

    public bool IsAvailable { get; set; }

    /// <summary>رنگ‌های محصول — حداکثر دو رنگ.</summary>
    public List<Guid> ColorIds { get; set; } = new();
}

public sealed record AddProductGalleryRequest
{
    [Required, StringLength(300)]
    public string FileName { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Title { get; set; }

    [StringLength(300)]
    public string? Alt { get; set; }

    public int DisplayOrder { get; set; }
}
