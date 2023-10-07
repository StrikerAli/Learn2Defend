using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class messageidadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MessageId",
                table: "TrainingRecord",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MessageId",
                table: "QuizRecord",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MessageId",
                table: "PhishingRecord",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MessageId",
                table: "TrainingRecord");

            migrationBuilder.DropColumn(
                name: "MessageId",
                table: "QuizRecord");

            migrationBuilder.DropColumn(
                name: "MessageId",
                table: "PhishingRecord");
        }
    }
}
