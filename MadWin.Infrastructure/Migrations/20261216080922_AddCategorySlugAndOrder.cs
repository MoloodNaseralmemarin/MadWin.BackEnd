using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MadWin.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCategorySlugAndOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                schema: "Production",
                table: "Categories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                schema: "Production",
                table: "Categories",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                schema: "Production",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Slug",
                schema: "Production",
                table: "Categories");
        }
    }
}
