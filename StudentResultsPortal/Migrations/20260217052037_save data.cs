using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentResultsPortal.Migrations
{
    /// <inheritdoc />
    public partial class savedata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Result",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RollNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Sem1 = table.Column<double>(type: "float", nullable: true),
                    Sem2 = table.Column<double>(type: "float", nullable: true),
                    Sem3 = table.Column<double>(type: "float", nullable: true),
                    Sem4 = table.Column<double>(type: "float", nullable: true),
                    Sem5 = table.Column<double>(type: "float", nullable: true),
                    Sem6 = table.Column<double>(type: "float", nullable: true),
                    Sem7 = table.Column<double>(type: "float", nullable: true),
                    Sem8 = table.Column<double>(type: "float", nullable: true),
                    CGPA = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Result", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Result");
        }
    }
}
