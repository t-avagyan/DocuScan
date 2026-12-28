using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocuScan.API.Migrations
{
    /// <inheritdoc />
    public partial class AddOcrFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExtractedText",
                table: "Documents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "OcrConfidence",
                table: "Documents",
                type: "real",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtractedText",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "OcrConfidence",
                table: "Documents");
        }
    }
}
