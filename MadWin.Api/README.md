# MadWin.Api

میزبان HTTP/JSON پروژه. هم‌زمان با `MadWin.WebHost` (MVC) اجرا می‌شود و **همان** لایه‌های Core / Application / Infrastructure را استفاده می‌کند.

## اجرا

```powershell
dotnet run --project MadWin.Api -c Debug
```

- آدرس پیش‌فرض: `http://localhost:5080`
- مستندات OpenAPI: `http://localhost:5080/openapi/v1.json`
- سلامت سرویس + اتصال دیتابیس: `http://localhost:5080/health`
- نمونهٔ درخواست‌ها: `MadWin.Api.http`

## تنظیمات

| کلید | توضیح |
|---|---|
| `ConnectionStrings:Development` / `Production` | در توسعه از `appsettings.Development.json`؛ روی سرور از `ConnectionStrings__Production` |
| `Jwt:Key` | **اجباری روی سرور** (متغیر `Jwt__Key`). در توسعه اگر خالی باشد یک کلید موقت ساخته می‌شود |
| `Jwt:Issuer` / `Jwt:Audience` / `Jwt:ExpiryMinutes` | پیش‌فرض‌ها در `appsettings.json` |
| `Cors:AllowedOrigins` | آرایهٔ دامنه‌های مجاز؛ خالی = بدون CORS |

کلید JWT را با User Secrets بگذارید، نه در فایل:

```powershell
dotnet user-secrets set "Jwt:Key" "<64+ کاراکتر تصادفی>" --project MadWin.Api
```

## مسیرها (فعلی)

| متد | مسیر | توضیح |
|---|---|---|
| GET | `/api/products?page=1&pageSize=20&q=` | فهرست صفحه‌بندی‌شده |
| GET | `/api/products/{id}` | جزئیات + گالری |
| POST | `/api/auth/login` | دریافت توکن JWT (محدودیت ۵ درخواست در دقیقه به ازای هر IP) |
| GET | `/api/auth/me` | کاربر توکن جاری (Bearer) |
| GET | `/health` | سلامت اپ و دیتابیس |
| GET | `/openapi/v1.json` | قرارداد OpenAPI |

## قواعد این پروژه

1. کنترلر API هرگز موجودیت دامنه برنمی‌گرداند؛ فقط رکوردهای `Contracts/`.
2. میزبان API به میزبان MVC درخواست HTTP نمی‌زند؛ هر دو مستقیم `MadWin.Application` را صدا می‌زنند.
3. ثبت سرویس‌ها در `MadWin.Infrastructure/Composition/MadWinServiceCollectionExtensions.cs` مشترک است؛ `Program.cs` هر میزبان فقط چیزهای مخصوص خودش (Cookie/JWT، View، CORS) را اضافه می‌کند.
4. احراز هویت API با JWT است و وب با کوکی؛ این دو قاطی نمی‌شوند.
