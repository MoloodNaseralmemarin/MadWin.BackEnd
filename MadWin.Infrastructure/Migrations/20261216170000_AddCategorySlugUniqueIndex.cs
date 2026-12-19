using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MadWin.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCategorySlugUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ایندکس یکتا روی اسلاگ، فقط برای ردیف‌های حذف‌نشده.
            // فیلتر باعث می‌شود حذف نرم، اسلاگ را قفل نکند.
            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                schema: "Production",
                table: "Categories",
                column: "Slug",
                unique: true,
                filter: "[IsDelete] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categories_Slug",
                schema: "Production",
                table: "Categories");
        }
    }
}
