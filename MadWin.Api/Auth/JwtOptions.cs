using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace MadWin.Api.Auth;

/// <summary>
/// تنظیمات JWT. کلید امضا هرگز داخل مخزن نباید باشد:
/// در توسعه از User Secrets و روی سرور از متغیر محیطی <c>Jwt__Key</c> خوانده می‌شود.
/// </summary>
public sealed class JwtOptions
{
    public string Key { get; init; } = string.Empty;
    public string Issuer { get; init; } = "MadWin.Api";
    public string Audience { get; init; } = "MadWin.Clients";
    public int ExpiryMinutes { get; init; } = 120;

    public static JwtOptions FromConfiguration(IConfiguration configuration, bool isDevelopment, ILogger logger)
    {
        var section = configuration.GetSection("Jwt");

        var key = section["Key"];
        if (string.IsNullOrWhiteSpace(key))
        {
            if (!isDevelopment)
            {
                throw new InvalidOperationException(
                    "کلید JWT تنظیم نشده است. روی سرور متغیر محیطی Jwt__Key را ست کنید.");
            }

            // در توسعه یک کلید موقت می‌سازیم تا اپ بالا بیاید؛ با ری‌استارت توکن‌های قبلی باطل می‌شوند.
            key = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64));
            logger.LogWarning("Jwt:Key تنظیم نشده است؛ برای این اجرا یک کلید موقت ساخته شد.");
        }

        return new JwtOptions
        {
            Key = key,
            Issuer = section["Issuer"] ?? "MadWin.Api",
            Audience = section["Audience"] ?? "MadWin.Clients",
            ExpiryMinutes = int.TryParse(section["ExpiryMinutes"], out var minutes) ? minutes : 120
        };
    }

    public TokenValidationParameters ToTokenValidationParameters() => new()
    {
        ValidateIssuer = true,
        ValidIssuer = Issuer,
        ValidateAudience = true,
        ValidAudience = Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30)
    };
}
