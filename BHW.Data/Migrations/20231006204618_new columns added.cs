using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class newcolumnsadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsClick",
                table: "TrainingRecord",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeliverd",
                table: "TrainingRecord",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsClick",
                table: "QuizRecord",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeliverd",
                table: "QuizRecord",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeliverd",
                table: "PhishingRecord",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsClick",
                table: "TrainingRecord");

            migrationBuilder.DropColumn(
                name: "IsDeliverd",
                table: "TrainingRecord");

            migrationBuilder.DropColumn(
                name: "IsClick",
                table: "QuizRecord");

            migrationBuilder.DropColumn(
                name: "IsDeliverd",
                table: "QuizRecord");

            migrationBuilder.DropColumn(
                name: "IsDeliverd",
                table: "PhishingRecord");
        }
    }
}
