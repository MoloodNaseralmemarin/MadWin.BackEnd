# ارتقا به .NET 10، افزودن MadWin.Api و تغییر نام Core → Domain

تاریخ: ۱۲ آذر ۱۴۰۵ — مسیر: `F:\16-MadWin\MadWin-BackEnd`

## وضعیت فعلی

- `dotnet build MadWin.sln` در **Debug** و **Release**: ۰ error.
- هر دو میزبان اجرا و تست شدند:
  - API: `/api/products`، `/api/products/{id}`، `/health`، `/openapi/v1.json` → `200`
  - API: `/api/auth/me` و لاگین اشتباه → `401`
  - WebHost: `/` (۵۶ کیلوبایت HTML)، `/Login`، `/Admin/Users` → `200`
- ساختار لایه‌ها: `MadWin.Domain` → `MadWin.Application` → `MadWin.Infrastructure` → (`MadWin.WebHost` + `MadWin.Api`)

---

## ۱) تغییر نام `MadWin.Core` → `MadWin.Domain`

| قبل | بعد |
|---|---|
| پوشه `MadWin.Core` | `MadWin.Domain` |
| `MadWin.Core.csproj` | `MadWin.Domain.csproj` |
| namespace `MadWin.Core.*` | `MadWin.Domain.*` |
| ۲۵۰ فایل با namespace/using قدیمی | به‌روزرسانی شد |
| `MadWin.sln` و همهٔ `ProjectReference`ها | به‌روزرسانی شد |

### پاک‌سازی `Shop2City.*` (۱۰۰ فایل)

| namespace قدیمی | namespace جدید |
|---|---|
| `Shop2City.Core.DTOs.*` | `MadWin.Domain.DTOs.*` |
| `Shop2City.Core.Generator` | `MadWin.Domain.Generator` |
| `Shop2City.Core.Senders` | `MadWin.Domain.Senders` |
| `Shop2City.Core.Services.Products` | `MadWin.Application.Services.Products` |
| `Shop2City.Core.Convertors` | `MadWin.Infrastructure.Convertors` |
| `Shop2City.Core.Security` | `MadWin.Infrastructure.Helpers` |
| `Shop2City.Core.Services.*` (بقیه) | `MadWin.Infrastructure.Repositories.Services.*` |
| `Shop2City.WebHost.*` | `MadWin.WebHost.*` |
| `Shop2City.Web.ViewComponents` | `MadWin.WebHost.ViewComponents` |
| `Shop2City.Web.Areas.Admin.Controllers` | `MadWin.WebHost.Areas.Admin.Controllers` |
| `Shop2City.Web.Areas.UserPanel.Controllers` (فقط `Controllers/OrdersController.cs`) | `MadWin.WebHost.Controllers`** |

** دلیل `**`: اگر آن یکی هم به `MadWin.WebHost.Areas.UserPanel.Controllers` می‌رفت، با
`Areas/UserPanel/Controllers/OrdersController.cs` هم‌نام و هم‌namespace می‌شد و بیلد می‌شکست.
این فایل در پوشهٔ ریشه است و واقعاً کنترلر ریشه (بدون Area) است.

### دو تلهٔ rename که دستی حل شد

1. `CartItem` داخل namespace تودرتوی `...CartItems.Core.Entities` بود (باقی‌ماندهٔ یک کپی قدیمی)؛
   تخت شد به `MadWin.Domain.Entities.CartItems` و `using`هایش اصلاح شد.
2. `CurtainComponentDetailRepository` از ارجاع نسبی `Core.Interfaces.ICurtainComponentDetailRepository`
   استفاده می‌کرد که پس از rename (به‌خاطر حل‌شدن نام از `MadWin.Core`) نمی‌شد؛ به نام کامل تغییر کرد.

### یک باگ پنهان که همین rename لو داد

`Views/_ViewImports.cshtml` و سه `_ViewImports` دیگر در Areas، تگ‌هلپرها را با نام اسمبلی قدیمی
`Shop2City.WebHost` ثبت می‌کردند؛ حالا `MadWin.WebHost` است و تگ‌هلپرهای پروژه دوباره واقعاً resolve می‌شوند.

---

## ۲) ارتقای نسخه‌ها

| پروژه | قبل | بعد |
|---|---|---|
| همهٔ پروژه‌ها | `net9.0` | `net10.0` |
| EF Core (Application/Infra/WebHost) | 9.0.0 / 9.0.5 | **10.0.16** |
| EF Core Tools | `10.0.0-preview` | **10.0.16** |
| Microsoft.Extensions.Configuration(.Json) | `10.0.0-preview` | **10.0.16** |
| Serilog.AspNetCore / Sinks.File / Sinks.MSSqlServer | 9.0.0 / 7.0.0 / 8.2.1-dev | **10.0.0 / 8.0.0 / 10.0.1** |
| dotnet-ef (local tool) | 7.0.5 | **10.0.16** |
| `Microsoft.AspNetCore.Mvc.Razor` 2.3.0 | در Core | **حذف** |
| Newtonsoft.Json | فقط ترنزیتیو | **13.0.4 صریح** در WebHost |

### نکتهٔ `Mvc.Razor 2.3.0`

حذف آن ساده نبود: `Domain` و `Infrastructure` واقعاً `IFormFile`، `ISession`، `SelectListItem` و
`PermissionCheckerAttribute` را استفاده می‌کنند و این پکیج قدیمی همین تایپ‌ها را تأمین می‌کرد.
موقتاً `<FrameworkReference Include="Microsoft.AspNetCore.App" />` گذاشته شد.
این بدهی فنی با انتقال `ICartRepository`/`SessionExtensions`/ویومدل‌ها بسته می‌شود.

---

## ۳) سرویس‌های مشترک

`MadWin.Infrastructure/Composition/MadWinServiceCollectionExtensions.cs`:

```csharp
builder.Services.AddMadWinCore(builder.Configuration, builder.Environment.EnvironmentName);
```

- همان رجیستری‌های قبلی، به‌علاوهٔ انتخاب connection string بر اساس محیط
  (`Production` → `Production`، بقیه → `Development`).
- `Program.cs` وب فقط Session/Cookie/CORS/MVC/Swiftlog خودش را دارد.

### تغییر رفتارهای عمدی در Program.cs

1. لاگ دیتابیسی فقط در Production (قبلاً هر اجرای لوکال، ۲.۳ میلیون ردیف در `Logs` تولید می‌ساخت).
2. `UseDeveloperExceptionPage` فقط در Development؛ در Production `UseExceptionHandler("/Home/Error")` + `UseHsts()`.
3. حذف بلوک دستی `SetBasePath`/`AddJsonFile` (خود `WebApplicationBuilder` انجام می‌دهد).

---

## ۴) `MadWin.Api`

```
MadWin.Api/
├── Program.cs                 JWT + RateLimit + OpenAPI + HealthChecks
├── Auth/JwtOptions.cs         کلید موقت فقط در Development
├── Auth/TokenService.cs
├── Contracts/                 DTOهای API (جدا از Entity/ViewModel)
├── Controllers/ProductsController.cs
├── Controllers/AuthController.cs
├── appsettings.json           بدون سکرت
├── appsettings.Development.json
├── Properties/launchSettings.json  (پورت 5080)
├── MadWin.Api.http
└── README.md
```

JWT جدا از کوکی وب، محدودیت ۵ لاگین در دقیقه برای هر IP، CORS از تنظیمات (خالی = بدون CORS)،
`/health` با چک دیتابیس، و `/openapi/v1.json`.

---

## ۵) فایل‌های کلیدی تغییریافته

| فایل | تغییر |
|---|---|
| `MadWin.Domain/**` | rename از `MadWin.Core`، حذف namespaceهای `Shop2City` |
| `MadWin.Domain/Entities/CartItems/CartItem.cs` | namespace تودرتو تخت شد |
| `MadWin.Infrastructure/Composition/MadWinServiceCollectionExtensions.cs` | **جدید** |
| `MadWin.Infrastructure/Repositories/CurtainComponentDetailRepository.cs` | ارجاع نسبی `Core.` اصلاح شد |
| `MadWin.WebHost/Program.cs` | بازنویسی با DI مشترک |
| `MadWin.WebHost/Infrastructure/RenderViewToString.cs` | منتقل‌شده از Infrastructure + `await` واقعی |
| `MadWin.WebHost/Views/_ViewImports.cshtml` و ۳ فایل Areas | `@addTagHelper *, MadWin.WebHost` |
| `MadWin.WebHost/Areas/Admin/Views/Users/Index.cshtml` | حذف `@using Azure.Core` |
| `MadWin.Api/**` | **جدید** |
| `MadWin.sln` | `MadWin.Domain` + `MadWin.Api` |

---

## ۶) قبل از دیپلوی

1. **ASP.NET Core 10 Hosting Bundle** روی سرور.
2. `ASPNETCORE_ENVIRONMENT` سرور را چک کن؛ برای `Production` متغیر `ConnectionStrings__Production` لازم است.
3. اسکیما: مدل اکنون با ستون‌های واقعی هم‌نام شده است (`[Column]` برای کلیدهای `Roles`/`Permissions`/`RolePermissions`/`UserRoles`،
   `Factor.TotalPrice → SubTotal`، `FactorDetail.Quantity → Count`، `Discount.DiscountCode → DisCountCode`، `Order.DiscountId → DisCountId`)؛
   با این حال جدول‌های `Settings`/`SlideShows`/`Properties`/`ProductProperties`/`CategorySelectedCalculations`/`UserProducts`/`UserLevels`/`LoginHistories`
   در دیتابیس فعلی وجود ندارند و `Articles`/`CustomOrders`/`OrderWidthPartsold`/`Orders.IsCurtainAdhesive` بلااستفاده‌اند —
   تصمیم دربارهٔ migration یا پاک‌سازی اسکیما قبل از دیپلوی لازم است.
4. سکرت‌های `MadWin.WebHost/appsettings.json` (رمز SQL، کلید قاصدک، SecretKey ری‌کپچا) هنوز آنجا هستند — rotate و به متغیر محیطی.
5. `Jwt__Key` روی سرور (۶۴+ کاراکتر تصادفی).

## ۷) قدم بعدی

انتقال وابستگی‌های ASP.NET از `Domain`/`Application` (Session، `IFormFile`، `SelectListItem`) و سپس
حذف `FrameworkReference`های موقت — بدهی باقی‌ماندهٔ ارتقا از همین‌جا بسته می‌شود.

---

## ۸) بازبینی و اصلاح موجودیت‌های `MadWin.Domain` (آذر ۱۴۰۵)

مدل EF با اسکیمای واقعی `panahpla_MadWinDB` مقایسه شد (dump مدل + `INFORMATION_SCHEMA` + اجرای واقعی کوئری‌ها).

### اصلاح‌های اعمال‌شده

| فایل | تغییر | دلیل |
|---|---|---|
| `Entities/Users/Role.cs` | `roleId` → `[Column("Id")]` | کلید واقعی جدول `Roles` ستون `Id` است، نه `roleId` |
| `Entities/Permissions/Permission.cs` | `permissionId` → `[Column("Id")]` | همان مشکل |
| `Entities/Permissions/RolePermission.cs` | `rolePermissionId` → `[Column("Id")]` | همان مشکل |
| `Entities/Users/UserRole.cs` | `userRoleId` → `[Column("Id")]` | همان مشکل |
| `Entities/Factors/Factor.cs` | `TotalPrice` → `[Column("SubTotal")]` | ستون دیتابیس `SubTotal` است |
| `Entities/Factors/FactorDetail.cs` | `Quantity` → `[Column("Count")]` + `IsNew` | ستون دیتابیس `Count` است؛ `IsNew` در مدل نبود |
| `Entities/Discounts/Discount.cs` | `[Column("DisCountCode")]` + `InitialCount` | هم‌نام‌سازی + فیلد جاافتاده |
| `Entities/DeliveryMethods/DeliveryMethod.cs` | `IsStatus` | ستون دیتابیس در مدل نبود |
| `Entities/Orders/Order.cs` | `[Column("DisCountId")]` | هم‌نام‌سازی صریح |
| `Entities/Products/ProductGallery.cs` | `isDelete` → `IsDelete` (+`[Column("isDelete")]`)، `CreateDate`/`LastUpdateDate` | نام‌گذاری + فیلدهای جاافتاده |
| `Entities/Products/ProductGroup.cs` | `[ForeignKey("parentId")]` → `[ForeignKey(nameof(ParentId))]` | حذف **shadow property** `parentId` که باعث `Invalid column name` می‌شد |
| `Entities/Products/CategorySelectedCalculationModel.cs` | `[ForeignKey(nameof(CalculationId))]` | حذف shadow property `CurtainComponentsId` |
| `Entities/Products/Product.cs` + `Entities/Users/User.cs` | حذف `Product.UserId`/`Product.User` و `User.Products` | ستون `UserId` در جدول `Products` وجود ندارد و هیچ کدی از آن استفاده نمی‌کرد |
| `Entities/Common/BaseEntity.cs` | حذف مقدار پیش‌فرض فارسی `Description` | Description باید null بماند تا دیتابیس/UI تصمیم بگیرد |
| `Infrastructure/Persistence/MadWinDBContext.cs` + `Api/Controllers/ProductsController.cs` | به‌روزرسانی `isDelete` → `IsDelete` | هم‌راستا با تغییر بالا |

### تأیید

- `dotnet build MadWin.sln -c Debug` و `-c Release`: ۰ error.
- dump مدل: shadow propertyهای `ProductGroup.parentId` و `CategorySelectedCalculation.CurtainComponentsId` حذف شدند.
- ۱۵ کوئری واقعی روی دیتابیس زنده (`Users`, `Roles`, `Permissions`, `UserRoles`, `RolePermissions`, `Factors`, `FactorDetails`,
  `Discounts`, `DeliveryMethods`, `Orders`, `ProductGroups`, `Products+ProductGalleries`, `UserDiscountCodes`, `OrderWidthParts`,
  `CurtainComponentDetails`) → همه `OK`.
- API (`/health`, `/api/products`, `/openapi/v1.json`) → `200`؛ WebHost (`/`, `/Login`) → `200`.

### تغییر نکرد (نیاز به تصمیم)

- جدول‌های بدون موجودیت: `Articles`، `CustomOrders`، `Orders.OrderWidthPartsold`.
- موجودیت‌های بدون جدول: `Setting`، `SlideShow`، `Property`، `PropertyTitle`، `PropertyTechnical`، `ProductProperty`،
  `PropertyTechnicalProduct`، `UserProduct`، `UserLevel`، `LoginHistory`، `CategorySelectedCalculationModel`.
- `Orders.IsCurtainAdhesive` فقط در دیتابیس است و در مدل نیست (ستون مرده).
- `RowVersion`/concurrency token، `DateTime.UtcNow`، و انتقال DTOها/`CartItem` از `Domain` به `Application` انجام نشد (تغییر بزرگ‌تر).
- migration جدید ساخته نشد؛ `__EFMigrationsHistory` دیتابیس خالی است و منبع حقیقت فعلاً اسکیمای دستی است.
