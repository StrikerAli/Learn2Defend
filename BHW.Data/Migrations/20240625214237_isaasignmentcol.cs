using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class isaasignmentcol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Link",
                table: "UserTrainingReport",
                newName: "TemplateString");

            migrationBuilder.AddColumn<bool>(
                name: "IsAssignment",
                table: "CampaignCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAssignment",
                table: "CampaignCategories");

            migrationBuilder.RenameColumn(
                name: "TemplateString",
                table: "UserTrainingReport",
                newName: "Link");
        }
    }
}
