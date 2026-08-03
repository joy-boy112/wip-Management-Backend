using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wipmanagement.api.Migrations
{
    public partial class AddNotificationCheckOutId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CheckOutId",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_CheckOutId",
                table: "Notifications",
                column: "CheckOutId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_CheckOuts_CheckOutId",
                table: "Notifications",
                column: "CheckOutId",
                principalTable: "CheckOuts",
                principalColumn: "CheckOutId",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_CheckOuts_CheckOutId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_CheckOutId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "CheckOutId",
                table: "Notifications");
        }
    }
}
