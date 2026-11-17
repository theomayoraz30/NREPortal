using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NREPortal.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddEnergyCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnergyCategories",
                columns: table => new
                {
                    EnergyCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YearlyProductionKwh = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnergyCategories", x => x.EnergyCategoryId);
                });

            migrationBuilder.InsertData(
                table: "EnergyCategories",
                columns: new[] { "EnergyCategoryId", "Name", "YearlyProductionKwh" },
                values: new object[,]
                {
                    { 1, "Hydraulique au fil de l'eau", 85000000.0 },
                    { 2, "Hydraulique à accumulation", 130000000.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnergyCategories");
        }
    }
}
