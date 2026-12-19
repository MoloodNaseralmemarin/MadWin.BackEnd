using System;
using System.Collections.Generic;
using System.Linq;
using MadWin.Domain.Entities.CommissionRates;
using MadWin.Domain.Entities.CurtainComponents;
using MadWin.Domain.Entities.DeliveryMethods;
using MadWin.Domain.Entities.Discounts;
using MadWin.Domain.Entities.Factors;
using MadWin.Domain.Entities.Orders;
using MadWin.Domain.Entities.Permissions;
using MadWin.Domain.Entities.Products;
using MadWin.Domain.Entities.Properties;
using MadWin.Domain.Entities.SentMessages;
using MadWin.Domain.Entities.Settings;
using MadWin.Domain.Entities.Slideshows;
using MadWin.Domain.Entities.Transactions;
using MadWin.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace MadWin.Infrastructure.Context
{
    public class MadWinDBContext : DbContext
    {
        public MadWinDBContext(DbContextOptions<MadWinDBContext> options) : base(options)
        {
        }

        public virtual DbSet<CurtainComponent> CurtainComponents { get; set; }

        #region Users Table
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }
        public virtual DbSet<LoginHistory> LoginHistories { get; set; }
        public virtual DbSet<UserProduct> UserProducts { get; set; }
        public virtual DbSet<UserDiscountCode> UserDiscountCodes { get; set; }

        public virtual DbSet<UserLevel> UserLevels { get; set; }
        #endregion

        #region Products Tables
        public virtual DbSet<Category> ProductGroups { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ProductGallery> ProductGalleries { get; set; }
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<Color> Colors { get; set; }
        public virtual DbSet<ProductColor> ProductColors { get; set; }
        public virtual DbSet<ProductPriceHistory> ProductPriceHistories { get; set; }

        public virtual DbSet<CategorySelectedCalculationModel> CategorySelectedCalculations { get; set; }
        #endregion

        #region Orders

        public virtual DbSet<Factor> Factors { get; set; }
        public virtual DbSet<FactorDetail> FactorDetails { get; set; }

        #endregion

        #region Orders
        public virtual DbSet<OrderWidthPart> OrderWidthParts { get; set; }
        public virtual DbSet<Order> Orders { get; set; }

        #endregion
        public virtual DbSet<CurtainComponentDetail> CurtainComponentDetails { get; set; }
        public virtual DbSet<CurtainComponentProductGroup> CurtainComponentProductGroups { get; set; }
        public virtual DbSet<CommissionRate> CommissionRates { get; set; }
        public virtual DbSet<DeliveryMethod> DeliveryMethods { get; set; }

        #region DisCounts
        public virtual DbSet<Discount> Discounts { get; set; }
        #endregion

        #region Permissions
        public virtual DbSet<Permission> Permissions { get; set; }
        public virtual DbSet<RolePermission> RolePermissions { get; set; }
        #endregion

        #region Properties
        public virtual DbSet<Property> Properties { get; set; }
        public virtual DbSet<ProductProperty> ProductProperties { get; set; }
        public virtual DbSet<PropertyTechnicalProduct> PropertyTechnicalProducts { get; set; }
        #endregion

        public virtual DbSet<SlideShow> SlideShows { get; set; }

        #region Settings
        public virtual DbSet<Setting> Setting { get; set; }
        #endregion
        public virtual DbSet<PropertyTitle> PropertyTitles { get; set; }
        public virtual DbSet<PropertyTechnical> propertyTechnicals { get; set; }

        public virtual DbSet<Sms> SentMessages { get; set; }

        public virtual DbSet<TransactionModel> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
                fk.DeleteBehavior = DeleteBehavior.Restrict;

            modelBuilder.Entity<Category>()
                .HasQueryFilter(u => !u.IsDelete);

            modelBuilder.Entity<Product>()
                .HasQueryFilter(u => !u.IsDelete);

            modelBuilder.Entity<ProductGallery>()
                .HasQueryFilter(u => !u.IsDelete);

            modelBuilder.Entity<Brand>()
                .HasQueryFilter(u => !u.IsDelete);

            modelBuilder.Entity<Color>()
                .HasQueryFilter(u => !u.IsDelete);

            modelBuilder.Entity<ProductColor>()
                .HasQueryFilter(u => !u.IsDelete);

            modelBuilder.Entity<ProductPriceHistory>()
                .HasQueryFilter(u => !u.IsDelete);

            // اسلاگ دسته‌بندی فقط بین دسته‌های حذف‌نشده یکتاست؛ فیلتر باعث می‌شود
            // حذف نرم، اسلاگ را قفل نکند و بتوان پس از حذف، اسلاگ را دوباره استفاده کرد.
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Slug)
                .IsUnique()
                .HasDatabaseName("IX_Categories_Slug")
                .HasFilter("[IsDelete] = 0");

            modelBuilder.Entity<Brand>()
                .HasIndex(b => b.Slug)
                .IsUnique()
                .HasDatabaseName("IX_Brands_Slug")
                .HasFilter("[IsDelete] = 0");

            // اسلاگ محصول اختیاری است (محصول‌های قدیمی اسلاگ ندارند)؛ مقادیر NULL
            // از ایندکس یکتا مستثنی می‌شوند تا چنیدن ردیفِ بدون اسلاگ مجاز بماند.
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Slug)
                .IsUnique()
                .HasDatabaseName("IX_Products_Slug")
                .HasFilter("[IsDelete] = 0 AND [Slug] IS NOT NULL");

            // کلید مرکب واسط رنگ‌ها + ترتیب نمایش گالری
            modelBuilder.Entity<ProductColor>()
                .HasKey(pc => new { pc.ProductId, pc.ColorId });

            modelBuilder.Entity<ProductGallery>()
                .HasIndex(g => g.ProductId)
                .HasDatabaseName("IX_ProductGalleries_ProductId");

            modelBuilder.Entity<ProductPriceHistory>()
                .HasIndex(h => h.ProductId)
                .HasDatabaseName("IX_ProductPriceHistories_ProductId");

            base.OnModelCreating(modelBuilder);
        }
    }
}
