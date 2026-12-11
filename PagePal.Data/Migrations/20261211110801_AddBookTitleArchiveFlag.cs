using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PagePal.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBookTitleArchiveFlag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "BookTitles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_BookTitles_IsArchived",
                table: "BookTitles",
                column: "IsArchived");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BookTitles_IsArchived",
                table: "BookTitles");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "BookTitles");
        }
    }
}
