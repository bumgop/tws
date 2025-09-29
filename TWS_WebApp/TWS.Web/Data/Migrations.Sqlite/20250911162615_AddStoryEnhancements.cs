using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TWS.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddStoryEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AudioUrl",
                table: "Stories",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullText",
                table: "Stories",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsSeriesFinale",
                table: "Stories",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SeriesId",
                table: "Stories",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SeriesOrder",
                table: "Stories",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Series",
                columns: table => new
                {
                    SeriesId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Series", x => x.SeriesId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stories_SeriesId",
                table: "Stories",
                column: "SeriesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stories_Series_SeriesId",
                table: "Stories",
                column: "SeriesId",
                principalTable: "Series",
                principalColumn: "SeriesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stories_Series_SeriesId",
                table: "Stories");

            migrationBuilder.DropTable(
                name: "Series");

            migrationBuilder.DropIndex(
                name: "IX_Stories_SeriesId",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "AudioUrl",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "FullText",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "IsSeriesFinale",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "SeriesId",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "SeriesOrder",
                table: "Stories");
        }
    }
}
