using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class newcolmuns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VideoThumbnail",
                table: "Video",
                newName: "VimeoId");

            migrationBuilder.AddColumn<string>(
                name: "PlanType",
                table: "Video",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlanType",
                table: "Video");

            migrationBuilder.RenameColumn(
                name: "VimeoId",
                table: "Video",
                newName: "VideoThumbnail");
        }
    }
}
