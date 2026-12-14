using System.Threading.RateLimiting;
using MadWin.Api.Auth;
using MadWin.Infrastructure.Composition;
using MadWin.Infrastructure.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ────── سرویس‌های مشترک با MadWin.WebHost ──────
builder.Services.AddMadWinCore(builder.Configuration, builder.Environment.EnvironmentName);

// ────── JWT ──────
using var bootstrapLoggerFactory = LoggerFactory.Create(logging => logging.AddConsole());
var jwtOptions = JwtOptions.FromConfiguration(
    builder.Configuration,
    builder.Environment.IsDevelopment(),
    bootstrapLoggerFactory.CreateLogger("Startup"));

builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton<TokenService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = jwtOptions.ToTokenValidationParameters());

builder.Services.AddAuthorization();

// ────── API ──────
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

// ────── Rate limiting (محافظت از لاگین در برابر brute-force) ──────
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});

// ────── CORS فقط برای دامنه‌های مجاز (از تنظیمات) ──────
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (allowedOrigins.Length > 0)
{
    builder.Services.AddCors(options => options.AddPolicy("ApiCors", policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
}

// ────── Health checks ──────
builder.Services.AddHealthChecks().AddDbContextCheck<MadWinDBContext>("database");

var app = builder.Build();

// ────── Pipeline ──────
app.UseExceptionHandler();
app.UseStatusCodePages();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

if (allowedOrigins.Length > 0)
{
    app.UseCors("ApiCors");
}

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapOpenApi();

// ────── Scalar: مستندسازی تعاملی API ──────
app.MapScalarApiReference(options =>
{
    options.Title = "MadWin API";
    options.Theme = ScalarTheme.DeepSpace;
    options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    options.PersistentAuthentication = true;
});

app.MapHealthChecks("/health");

app.Run();
