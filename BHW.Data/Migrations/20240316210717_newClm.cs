using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class newClm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TimeZone",
                table: "PhishingCampaign",
                type: "varchar(50)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TimeZone",
                table: "PhishingCampaign");
        }
    }
}
