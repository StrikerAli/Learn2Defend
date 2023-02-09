using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateQuizENtity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quiz_QuizCategories_CategoryFkId",
                table: "Quiz");

            migrationBuilder.DropIndex(
                name: "IX_Quiz_CategoryFkId",
                table: "Quiz");

            migrationBuilder.DropColumn(
                name: "CategoryFkId",
                table: "Quiz");

            migrationBuilder.AddColumn<bool>(
                name: "IsDuplicate",
                table: "Quiz",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDuplicate",
                table: "Quiz");

            migrationBuilder.AddColumn<long>(
                name: "CategoryFkId",
                table: "Quiz",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Quiz_CategoryFkId",
                table: "Quiz",
                column: "CategoryFkId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quiz_QuizCategories_CategoryFkId",
                table: "Quiz",
                column: "CategoryFkId",
                principalTable: "QuizCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
