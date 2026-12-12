# ارتقا به .NET 10 و افزودن MadWin.Api

تاریخ: ۱۲ آذر ۱۴۰۵ — مسیر: `F:\16-MadWin\MadWin-BackEnd`

## نتیجه

- `dotnet build MadWin.sln` در **Debug** و **Release** بدون خطا (۰ error).
- API واقعاً اجرا و تست شد: `/api/products` روی دیتابیس واقعی `panahpla_MadWinDB` داده برگرداند (`200`)، `/health` = `Healthy`، `/api/auth/me` بدون توکن = `401`، لاگین اشتباه = `401`.
- WebHost با `Program.cs` جدید بالا آمد و صفحهٔ اصلی `200` داد.

---

## ۱) ارتقای نسخه‌ها

| پروژه | قبل | بعد |
|---|---|---|
| همهٔ پروژه‌ها | `net9.0` | `net10.0` |
| EF Core (Application/Infra/WebHost) | 9.0.0 / 9.0.5 | **10.0.16** (یکدست) |
| EF Core Tools | `10.0.0-preview` | **10.0.16** |
| Microsoft.Extensions.Configuration(.Json) | `10.0.0-preview` | **10.0.16** |
| Serilog.AspNetCore | 9.0.0 | **10.0.0** |
| Serilog.Sinks.File | 7.0.0 | **8.0.0** |
| Serilog.Sinks.MSSqlServer | `8.2.1-dev-00131` | **10.0.1** |
| dotnet-ef (local tool) | 7.0.5 | **10.0.16** |
| `Microsoft.AspNetCore.Mvc.Razor` 2.3.0 | در Core | **حذف شد** |
| Newtonsoft.Json | فقط ترنزیتیو | **13.0.4 صریح** در WebHost |

### نکتهٔ مهم دربارهٔ `Mvc.Razor 2.3.0`

حذف آن آسان نبود: `Core` و `Infrastructure` واقعاً از تایپ‌های ASP.NET استفاده می‌کنند
(`IFormFile`, `ISession`, `SelectListItem`, `PermissionCheckerAttribute`). این پکیج قدیمی
همین تایپ‌ها را به‌صورت اتفاقی تأمین می‌کرد. موقتاً جای آن
`<FrameworkReference Include="Microsoft.AspNetCore.App" />` گذاشته شد تا بیلد سالم باشد.
این یک بدهی فنی ثبت‌شده است و در قدم بعدی با انتقال `ICartRepository`/`SessionExtensions`/`ViewModel`
به لایه‌های درست، حذف می‌شود.

---

## ۲) ثبت سرویس‌های مشترک

فایل جدید: `MadWin.Infrastructure/Composition/MadWinServiceCollectionExtensions.cs`

```csharp
services.AddMadWinCore(configuration, environmentName);
```

- همان ۴۰ رجیستری قبلی `Program.cs`، به‌علاوهٔ انتخاب connection string بر اساس محیط:
  - `Production` → `ConnectionStrings:Production`
  - بقیه → `ConnectionStrings:Development`
- `SmsSettings` هم همان‌جا bind می‌شود.
- `Program.cs` وب حالا فقط چیزهای مخصوص خودش را دارد: Session، Cookie، CORS، MVC، Serilog، `IViewRenderService`.

### تغییر رفتارهای عمدی در Program.cs

1. **لاگ دیتابیسی فقط در Production.** قبلاً هر اجرای لوکال در جدول `Logs` دیتابیس تولید می‌نوشت
   (۲.۳ میلیون ردیف و ۳۷۹ مگابایت، بیشترش از `localhost:5218`).
2. **`UseDeveloperExceptionPage` فقط در Development.** در Production: `UseExceptionHandler("/Home/Error")` + `UseHsts()`.
3. بلوک دستی `builder.Configuration.SetBasePath(...)` حذف شد؛ `WebApplication.CreateBuilder` خودش
   `appsettings.{Environment}.json` را می‌خواند.

---

## ۳) پروژهٔ جدید `MadWin.Api`

```
MadWin.Api/
├── Program.cs                 JWT + RateLimit + OpenAPI + HealthChecks
├── Auth/JwtOptions.cs         خواندن/اعتبارسنجی تنظیمات، کلید موقت فقط در Development
├── Auth/TokenService.cs       ساخت توکن
├── Contracts/                 DTOهای API (جدا از Entity و ViewModel)
├── Controllers/ProductsController.cs
├── Controllers/AuthController.cs
├── appsettings.json           بدون هیچ سکرتی
├── appsettings.Development.json
├── Properties/launchSettings.json  (پورت 5080)
├── MadWin.Api.http
└── README.md
```

- **JWT** فقط برای API؛ وب همان کوکی را نگه می‌دارد. کلید امضا در مخزن نیست:
  `Jwt:Key` از User Secrets/متغیر محیطی؛ در Production اگر خالی باشد اپ عمداً بالا نمی‌آید.
- **Rate limit** روی `/api/auth/login`: ۵ درخواست در دقیقه برای هر IP.
- **CORS** فقط از `Cors:AllowedOrigins`؛ اگر خالی باشد هیچ policy اعمال نمی‌شود (برخلاف `AllowAnyOrigin` وب).
- **Health check** با `AddDbContextCheck` روی `/health`.
- **OpenAPI** روی `/openapi/v1.json`.
- هیچ سکرتی در `appsettings.json` API نیست.

---

## ۴) فایل‌های تغییریافته/جدید

| فایل | تغییر |
|---|---|
| `MadWin.Core/MadWin.Core.csproj` | net10 + FrameworkReference، حذف Mvc.Razor |
| `MadWin.Application/MadWin.Application.csproj` | net10 + EF 10 |
| `MadWin.Infrastructure/MadWin.Infrastructure.csproj` | net10 + EF 10 + FrameworkReference |
| `MadWin.WebHost/MadWin.WebHost.csproj` | net10 + پکیج‌های پایدار + Newtonsoft.Json صریح |
| `MadWin.Infrastructure/Composition/MadWinServiceCollectionExtensions.cs` | **جدید** |
| `MadWin.WebHost/Program.cs` | بازنویسی با DI مشترک + اصلاحات بالا |
| `MadWin.WebHost/Infrastructure/RenderViewToString.cs` | **منتقل‌شده** از Infrastructure؛ `RenderAsync` هم حالا await می‌شود |
| `MadWin.Infrastructure/Convertors/RenderViewToString.cs` | حذف شد (کد مرده بود) |
| `MadWin.WebHost/Areas/Admin/Views/Users/Index.cshtml` | حذف `@using Azure.Core` (خطای بیلد) |
| `MadWin.WebHost/.config/dotnet-tools.json` | dotnet-ef 10.0.16 |
| `MadWin.Api/**` | **جدید** |
| `MadWin.sln` | افزودن `MadWin.Api` |

---

## ۵) کارهایی که قبل از دیپلوی باید انجام شود

1. **ASP.NET Core 10 Hosting Bundle** روی سرور نصب شود (وگرنه اپ بالا نمی‌آید).
2. مقدار `ASPNETCORE_ENVIRONMENT` سرور را چک کن. اگر `Production` است، حالا از
   `ConnectionStrings__Production` استفاده می‌شود؛ اگر نام دیگری است، همان `Development` قبلی.
3. **اسکیما**: `Orders.DisCountId` / `Discounts.DisCountCode` هنوز با مدل (`DiscountId`/`DiscountCode`)
   نمی‌خواند. EF Core 10 هم همان خطای ستون را می‌دهد؛ قبل از هر دیپلوی یک migration/اسکریپت هم‌سطح‌سازی لازم است.
4. سکرت‌های `MadWin.WebHost/appsettings.json` (رمز SQL، کلید قاصدک، SecretKey ری‌کپچا) هنوز سر جایشان هستند؛
   این ارتقا آن‌ها را پاک نکرد — باید rotate و به متغیر محیطی منتقل شوند.
5. `Jwt__Key` روی سرور ست شود (حداقل ۶۴ کاراکتر تصادفی).

## ۶) قدم بعدی پیشنهادی

انتقال وابستگی‌های ASP.NET از Core/Application (کارت سبد، Session، `IFormFile`, `SelectListItem`) و
حذف `FrameworkReference`های موقت — همین کار هم لایه‌ها را درست می‌کند هم یکی از بدهی‌های ارتقا را می‌بندد.
