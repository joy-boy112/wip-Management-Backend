using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wipmanagement.api.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckOutStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "CheckOuts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "CheckOuts");
        }
    }
}
