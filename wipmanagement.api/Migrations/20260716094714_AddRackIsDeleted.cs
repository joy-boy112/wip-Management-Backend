using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wipmanagement.api.Migrations
{
    /// <inheritdoc />
    public partial class AddRackIsDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Racks",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Racks");
        }
    }
}
