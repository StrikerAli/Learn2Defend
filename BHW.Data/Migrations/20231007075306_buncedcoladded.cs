using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class buncedcoladded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Bounced",
                table: "TrainingRecord",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Bounced",
                table: "QuizRecord",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Bounced",
                table: "PhishingRecord",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bounced",
                table: "TrainingRecord");

            migrationBuilder.DropColumn(
                name: "Bounced",
                table: "QuizRecord");

            migrationBuilder.DropColumn(
                name: "Bounced",
                table: "PhishingRecord");
        }
    }
}
