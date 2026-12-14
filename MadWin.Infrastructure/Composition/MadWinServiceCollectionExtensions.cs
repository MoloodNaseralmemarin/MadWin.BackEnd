using MadWin.Application.Repositories;
using MadWin.Application.Services;
using MadWin.Domain.Interfaces;
using MadWin.Domain.Settings;
using MadWin.Infrastructure.Context;
using MadWin.Infrastructure.Repositories;
using MadWin.Infrastructure.Repositories.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MadWin.Infrastructure.Repositories.Services.Permissions;
using MadWin.Infrastructure.Repositories.Services.ProductImages;
using MadWin.Application.Services.Products;
using MadWin.Infrastructure.Repositories.Services.Properties;
using MadWin.Infrastructure.Repositories.Services.PropertyTechnicalProducts;
using MadWin.Infrastructure.Repositories.Services.PropertyTechnicals;
using MadWin.Infrastructure.Repositories.Services.PropertyTitles;
using MadWin.Infrastructure.Repositories.Services.Transactions;

namespace MadWin.Infrastructure.Composition;

/// <summary>
/// ثبت مشترک سرویس‌ها برای همهٔ میزبان‌ها (MVC و API).
/// هر میزبان فقط چیزهای مخصوص خودش (MVC/Cookie یا API/JWT) را اضافه می‌کند.
/// </summary>
public static class MadWinServiceCollectionExtensions
{
    public static IServiceCollection AddMadWinCore(
        this IServiceCollection services,
        IConfiguration configuration,
        string environmentName)
    {
        // ────── Database Context ──────
        var connectionName = string.Equals(environmentName, "Production", StringComparison.OrdinalIgnoreCase)
            ? "Production"
            : "Development";

        var connectionString = configuration.GetConnectionString(connectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{connectionName}' is not configured. " +
                "برای سرور، آن را در متغیر محیطی ConnectionStrings__Production بگذارید.");
        }

        services.AddDbContext<MadWinDBContext>(options => options.UseSqlServer(connectionString));

        // ────── Repositories & Services ──────
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<INumberRoundingService, NumberRoundingService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserPanelService, UserPanelService>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderWidthPartRepository, OrderWidthPartRepository>();
        services.AddScoped<ICurtainComponentProductGroupRepository, CurtainComponentProductGroupRepository>();
        services.AddScoped<ICurtainComponentDetailService, CurtainComponentDetailService>();
        services.AddScoped<ICurtainComponentDetailRepository, CurtainComponentDetailRepository>();
        services.AddScoped<IDeliveryMethodRepository, DeliveryMethodRepository>();
        services.AddScoped<IDeliveryMethodService, DeliveryMethodService>();
        services.AddScoped<IDiscountRepository, DiscountRepository>();
        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IFactorRepository, FactorRepository>();
        services.AddScoped<IFactorService, FactorService>();
        services.AddScoped<IFactorDetailRepository, FactorDetailRepository>();
        services.AddScoped<IFactorDetailService, FactorDetailService>();
        services.AddScoped<IUserDiscountCodeRepository, UserDiscountCodeRepository>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductGroupRepository, ProductGroupRepository>();
        services.AddScoped<IProductGroupService, ProductGroupService>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IProductImageService, ProductImageService>();
        services.AddScoped<IPropertyTechnicalProductService, PropertyTechnicalProductService>();
        services.AddScoped<ICommissionRateRepository, CommissionRateRepository>();
        services.AddScoped<ICurtainComponentRepository, CurtainComponentRepository>();
        services.AddScoped<ICommissionRatesService, CommissionRatesService>();
        services.AddScoped<ICurtainComponentService, CurtainComponentService>();
        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IPropertyTitleService, PropertyTitleService>();
        services.AddScoped<IPropertyTechnicalService, PropertyTechnicalService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<ISmsRepository, SmsRepository>();
        services.AddScoped<ISmsSenderService, SmsSenderService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        // ────── Settings ──────
        services.Configure<SmsSettings>(configuration.GetSection("SmsSettings"));

        return services;
    }
}
