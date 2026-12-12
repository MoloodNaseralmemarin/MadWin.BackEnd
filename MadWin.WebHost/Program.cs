using MadWin.Infrastructure.Composition;
using MadWin.WebHost.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;

var builder = WebApplication.CreateBuilder(args);

// ────── Logging (Serilog) ──────
// فقط در Production داخل دیتابیس لاگ می‌نویسیم؛ اجرای لوکال نباید دیتابیس تولید را پر کند.
var loggerConfiguration = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext();

if (builder.Environment.IsProduction())
{
    loggerConfiguration.WriteTo.MSSqlServer(
        connectionString: builder.Configuration.GetConnectionString("Production"),
        sinkOptions: new MSSqlServerSinkOptions
        {
            TableName = "Logs",
            AutoCreateSqlTable = true
        },
        columnOptions: new ColumnOptions
        {
            Store = new Collection<StandardColumn>
            {
                StandardColumn.Message,
                StandardColumn.Level,
                StandardColumn.TimeStamp,
                StandardColumn.Exception
            }
        }
    );
}

Log.Logger = loggerConfiguration.CreateLogger();
builder.Host.UseSerilog();

// ────── Database Context + Repositories + Services (مشترک با MadWin.Api) ──────
builder.Services.AddMadWinCore(builder.Configuration, builder.Environment.EnvironmentName);

// ────── رندر ویو به رشته (فقط میزبان MVC) ──────
builder.Services.AddScoped<IViewRenderService, RenderViewToString>();

// ────── Session & Caching ──────
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // فقط وقتی https بود Secure می‌شود
    options.Cookie.SameSite = SameSiteMode.Lax; // معمولا کفایت می‌کنه
});

// ────── Authentication ──────
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    });

// ────── CORS ──────
builder.Services.AddCors(options =>
{
    options.AddPolicy("EnableCors", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ────── MVC & Razor ──────
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();

// ────── Build App ──────
var app = builder.Build();

// ────── Error Handling ──────
if (app.Environment.IsProduction())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

// ────── Middleware ──────
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("EnableCors");

app.UseSession();           // 👈 خیلی مهم: قبل از Auth و Authorization
app.UseAuthentication();
app.UseAuthorization();

// ────── Endpoints ──────
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// ────── Run ──────
app.Run();
