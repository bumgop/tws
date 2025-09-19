using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TWS.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddThemeType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Themes_Name",
                table: "Themes");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Themes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Themes_Name_Type",
                table: "Themes",
                columns: new[] { "Name", "Type" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Themes_Name_Type",
                table: "Themes");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Themes");

            migrationBuilder.CreateIndex(
                name: "IX_Themes_Name",
                table: "Themes",
                column: "Name",
                unique: true);
        }
    }
}
