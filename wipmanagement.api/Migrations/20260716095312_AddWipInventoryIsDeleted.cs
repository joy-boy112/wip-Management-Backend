using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wipmanagement.api.Migrations
{
    /// <inheritdoc />
    public partial class AddWipInventoryIsDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "WipInventories",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "WipInventories");
        }
    }
}
