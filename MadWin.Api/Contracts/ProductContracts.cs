namespace MadWin.Api.Contracts;

/// <summary>قراردادهای API از موجودیت‌های دامنه جدا هستند تا تغییر مدل دیتابیس قرارداد کلاینت را نشکند.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

public sealed record ProductSummaryDto(
    int Id,
    string? Title,
    int Price,
    bool IsAvailable,
    string? ImageUrl);

public sealed record ProductDetailsDto(
    int Id,
    string? Title,
    string? ShortDescription,
    string? FullDescription,
    int Price,
    bool IsAvailable,
    IReadOnlyList<ProductImageDto> Images);

public sealed record ProductImageDto(string? FileName, string? Title, string? Alt);
