using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wipmanagement.api.Migrations
{
    /// <inheritdoc />
    public partial class NotificationCheckout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add columns only if they do not already exist (protect against running migration twice)
            migrationBuilder.Sql(@"
IF COL_LENGTH('WipInventories','CreatedByEmployeeId') IS NULL
BEGIN
    ALTER TABLE [WipInventories] ADD [CreatedByEmployeeId] int NULL;
END
");

            migrationBuilder.Sql(@"
IF COL_LENGTH('WipInventories','CreatedDate') IS NULL
BEGIN
    ALTER TABLE [WipInventories] ADD [CreatedDate] datetime2 NULL;
END
");

            migrationBuilder.Sql(@"
IF COL_LENGTH('Notifications','CheckOutId') IS NULL
BEGIN
    ALTER TABLE [Notifications] ADD [CheckOutId] int NULL;
END
");

            migrationBuilder.Sql(@"
IF COL_LENGTH('Notifications','RecipientEmployeeId') IS NULL
BEGIN
    ALTER TABLE [Notifications] ADD [RecipientEmployeeId] int NULL;
END
");

            migrationBuilder.Sql(@"
IF COL_LENGTH('Notifications','RecipientRole') IS NULL
BEGIN
    ALTER TABLE [Notifications] ADD [RecipientRole] nvarchar(max) NOT NULL DEFAULT('');
END
");

            migrationBuilder.CreateTable(
                name: "CheckoutRequests",
                columns: table => new
                {
                    CheckoutRequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RequestedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckoutRequests", x => x.CheckoutRequestId);
                    table.ForeignKey(
                        name: "FK_CheckoutRequests_WipInventories_InventoryId",
                        column: x => x.InventoryId,
                        principalTable: "WipInventories",
                        principalColumn: "WipInventoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CheckoutRequests_InventoryId",
                table: "CheckoutRequests",
                column: "InventoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CheckoutRequests");

            // Drop columns only if they exist
            migrationBuilder.Sql(@"
IF COL_LENGTH('WipInventories','CreatedByEmployeeId') IS NOT NULL
BEGIN
    ALTER TABLE [WipInventories] DROP COLUMN [CreatedByEmployeeId];
END
");

            migrationBuilder.Sql(@"
IF COL_LENGTH('WipInventories','CreatedDate') IS NOT NULL
BEGIN
    ALTER TABLE [WipInventories] DROP COLUMN [CreatedDate];
END
");

            migrationBuilder.Sql(@"
IF COL_LENGTH('Notifications','CheckOutId') IS NOT NULL
BEGIN
    ALTER TABLE [Notifications] DROP COLUMN [CheckOutId];
END
");

            migrationBuilder.Sql(@"
IF COL_LENGTH('Notifications','RecipientEmployeeId') IS NOT NULL
BEGIN
    ALTER TABLE [Notifications] DROP COLUMN [RecipientEmployeeId];
END
");

            migrationBuilder.Sql(@"
IF COL_LENGTH('Notifications','RecipientRole') IS NOT NULL
BEGIN
    ALTER TABLE [Notifications] DROP COLUMN [RecipientRole];
END
");
        }
    }
}
