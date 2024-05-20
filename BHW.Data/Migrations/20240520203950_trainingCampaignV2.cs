using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHW.Data.Migrations
{
    /// <inheritdoc />
    public partial class trainingCampaignV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NotificationTemplateId",
                table: "CampaignNotifications",
                newName: "UserNotifyTemplateId");

            migrationBuilder.AddColumn<long>(
                name: "AdminNotifyTemplateId",
                table: "CampaignNotifications",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "ManagerNotifyTemplateId",
                table: "CampaignNotifications",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "ReSendReminderDays",
                table: "CampaignNotifications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SendReminderDays",
                table: "CampaignNotifications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "TrainingCampaignV2Id",
                table: "CampaignGroups",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "TrainingCampaignV2Id",
                table: "CampaignCategories",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TrainingCampaignV2",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(100)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrainingFrequency = table.Column<string>(type: "varchar(30)", nullable: false),
                    SpecificEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OverDays = table.Column<int>(type: "int", nullable: false),
                    OverPeriod = table.Column<string>(type: "varchar(30)", nullable: true),
                    AllowAfterDueDate = table.Column<bool>(type: "bit", nullable: false),
                    CampaignNotificationsId = table.Column<long>(type: "bigint", nullable: true),
                    EnableSurvey = table.Column<bool>(type: "bit", nullable: false),
                    EnableAutoEnrollment = table.Column<bool>(type: "bit", nullable: false),
                    AllowComments = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "varchar(25)", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateDeleted = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingCampaignV2", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingCampaignV2_CampaignNotifications_CampaignNotificationsId",
                        column: x => x.CampaignNotificationsId,
                        principalTable: "CampaignNotifications",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CampaignGroups_TrainingCampaignV2Id",
                table: "CampaignGroups",
                column: "TrainingCampaignV2Id");

            migrationBuilder.CreateIndex(
                name: "IX_CampaignCategories_TrainingCampaignV2Id",
                table: "CampaignCategories",
                column: "TrainingCampaignV2Id");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingCampaignV2_CampaignNotificationsId",
                table: "TrainingCampaignV2",
                column: "CampaignNotificationsId");

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignCategories_TrainingCampaignV2_TrainingCampaignV2Id",
                table: "CampaignCategories",
                column: "TrainingCampaignV2Id",
                principalTable: "TrainingCampaignV2",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CampaignGroups_TrainingCampaignV2_TrainingCampaignV2Id",
                table: "CampaignGroups",
                column: "TrainingCampaignV2Id",
                principalTable: "TrainingCampaignV2",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CampaignCategories_TrainingCampaignV2_TrainingCampaignV2Id",
                table: "CampaignCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_CampaignGroups_TrainingCampaignV2_TrainingCampaignV2Id",
                table: "CampaignGroups");

            migrationBuilder.DropTable(
                name: "TrainingCampaignV2");

            migrationBuilder.DropIndex(
                name: "IX_CampaignGroups_TrainingCampaignV2Id",
                table: "CampaignGroups");

            migrationBuilder.DropIndex(
                name: "IX_CampaignCategories_TrainingCampaignV2Id",
                table: "CampaignCategories");

            migrationBuilder.DropColumn(
                name: "AdminNotifyTemplateId",
                table: "CampaignNotifications");

            migrationBuilder.DropColumn(
                name: "ManagerNotifyTemplateId",
                table: "CampaignNotifications");

            migrationBuilder.DropColumn(
                name: "ReSendReminderDays",
                table: "CampaignNotifications");

            migrationBuilder.DropColumn(
                name: "SendReminderDays",
                table: "CampaignNotifications");

            migrationBuilder.DropColumn(
                name: "TrainingCampaignV2Id",
                table: "CampaignGroups");

            migrationBuilder.DropColumn(
                name: "TrainingCampaignV2Id",
                table: "CampaignCategories");

            migrationBuilder.RenameColumn(
                name: "UserNotifyTemplateId",
                table: "CampaignNotifications",
                newName: "NotificationTemplateId");
        }
    }
}
