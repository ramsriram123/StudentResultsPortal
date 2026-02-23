using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentResultsPortal.Migrations
{
    /// <inheritdoc />
    public partial class userstbls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Dept",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Dept",
                table: "Users");
        }
    }
}
