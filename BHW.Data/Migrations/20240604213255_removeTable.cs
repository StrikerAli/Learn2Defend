using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class removeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CampaignCategories_TrainingCampaign_TrainingCampaignId",
                table: "CampaignCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_CampaignGroups_TrainingCampaign_TrainingCampaignId",
                table: "CampaignGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_CampaignNotifications_TrainingCampaign_TrainingCampaignId",
                table: "CampaignNotifications");

            migrationBuilder.DropTable(
                name: "TrainingCampaign");

            migrationBuilder.DropIndex(
                name: "IX_CampaignNotifications_TrainingCampaignId",
                table: "CampaignNotifications");

            migrationBuilder.DropIndex(
                name: "IX_CampaignGroups_TrainingCampaignId",
                table: "CampaignGroups");

            migrationBuilder.DropIndex(
                name: "IX_CampaignCategories_TrainingCampaignId",
                table: "CampaignCategories");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TrainingCampaign",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AllowAfterDueDate = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateDeleted = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: false),
                    EnableAutoEnrollment = table.Column<bool>(type: "bit", nullable: false),
                    EnableSurvey = table.Column<bool>(type: "bit", nullable: false),
                    FrequencyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", nullable: true),
                    OverDays = table.Column<int>(type: "int", nullable: false),
                    OverPeriod = table.Column<string>(type: "varchar(30)", nullable: true),
                    RowId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "varchar(25)", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrainingFrequency = table.Column<string>(type: "varchar(30)", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingCampaign", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CampaignNotifications_TrainingCampaignId",
                table: "CampaignNotifications",
                column: "TrainingCampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_CampaignGroups_TrainingCampaignId",
                table: "CampaignGroups",
                column: "TrainingCampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_CampaignCategories_TrainingCampaignId",
                table: "CampaignCategories",
                column: "TrainingCampaignId");

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignCategories_TrainingCampaign_TrainingCampaignId",
                table: "CampaignCategories",
                column: "TrainingCampaignId",
                principalTable: "TrainingCampaign",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignGroups_TrainingCampaign_TrainingCampaignId",
                table: "CampaignGroups",
                column: "TrainingCampaignId",
                principalTable: "TrainingCampaign",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignNotifications_TrainingCampaign_TrainingCampaignId",
                table: "CampaignNotifications",
                column: "TrainingCampaignId",
                principalTable: "TrainingCampaign",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
