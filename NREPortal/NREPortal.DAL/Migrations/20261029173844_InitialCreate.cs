using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NREPortal.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NreSources",
                columns: table => new
                {
                    NreSourceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NreSources", x => x.NreSourceId);
                });

            migrationBuilder.CreateTable(
                name: "NreProductions",
                columns: table => new
                {
                    NreProductionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NreSourceId = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<DateOnly>(type: "date", nullable: false),
                    ProductionKwh = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NreProductions", x => x.NreProductionId);
                    table.ForeignKey(
                        name: "FK_NreProductions_NreSources_NreSourceId",
                        column: x => x.NreSourceId,
                        principalTable: "NreSources",
                        principalColumn: "NreSourceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "NreSources",
                columns: new[] { "NreSourceId", "Label", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, "PV", "Photovoltaïque", "pv" },
                    { 2, "mini-hydr.", "Mini-Hydraulique", "mini-hydraulique" },
                    { 3, "Eolien", "Eolien", "eolien" },
                    { 4, "Bio-gaz", "Biogaz", "biogaz" }
                });

            migrationBuilder.InsertData(
                table: "NreProductions",
                columns: new[] { "NreProductionId", "Month", "NreSourceId", "ProductionKwh" },
                values: new object[,]
                {
                    { 101, new DateOnly(2025, 1, 1), 1, 41667.0 },
                    { 102, new DateOnly(2025, 2, 1), 1, 62500.0 },
                    { 103, new DateOnly(2025, 3, 1), 1, 93750.0 },
                    { 104, new DateOnly(2025, 4, 1), 1, 125000.0 },
                    { 105, new DateOnly(2025, 5, 1), 1, 156250.0 },
                    { 106, new DateOnly(2025, 6, 1), 1, 177083.0 },
                    { 107, new DateOnly(2025, 7, 1), 1, 177083.0 },
                    { 108, new DateOnly(2025, 8, 1), 1, 156250.0 },
                    { 109, new DateOnly(2025, 9, 1), 1, 114583.0 },
                    { 110, new DateOnly(2025, 10, 1), 1, 72917.0 },
                    { 111, new DateOnly(2025, 11, 1), 1, 41667.0 },
                    { 112, new DateOnly(2025, 12, 1), 1, 31250.0 },
                    { 201, new DateOnly(2025, 1, 1), 2, 24000.0 },
                    { 202, new DateOnly(2025, 2, 1), 2, 24000.0 },
                    { 203, new DateOnly(2025, 3, 1), 2, 32000.0 },
                    { 204, new DateOnly(2025, 4, 1), 2, 44000.0 },
                    { 205, new DateOnly(2025, 5, 1), 2, 64000.0 },
                    { 206, new DateOnly(2025, 6, 1), 2, 72000.0 },
                    { 207, new DateOnly(2025, 7, 1), 2, 64000.0 },
                    { 208, new DateOnly(2025, 8, 1), 2, 48000.0 },
                    { 209, new DateOnly(2025, 9, 1), 2, 36000.0 },
                    { 210, new DateOnly(2025, 10, 1), 2, 28000.0 },
                    { 211, new DateOnly(2025, 11, 1), 2, 24000.0 },
                    { 212, new DateOnly(2025, 12, 1), 2, 20000.0 },
                    { 301, new DateOnly(2025, 1, 1), 3, 40000.0 },
                    { 302, new DateOnly(2025, 2, 1), 3, 37333.0 },
                    { 303, new DateOnly(2025, 3, 1), 3, 34667.0 },
                    { 304, new DateOnly(2025, 4, 1), 3, 26667.0 },
                    { 305, new DateOnly(2025, 5, 1), 3, 21333.0 },
                    { 306, new DateOnly(2025, 6, 1), 3, 16000.0 },
                    { 307, new DateOnly(2025, 7, 1), 3, 16000.0 },
                    { 308, new DateOnly(2025, 8, 1), 3, 16000.0 },
                    { 309, new DateOnly(2025, 9, 1), 3, 21333.0 },
                    { 310, new DateOnly(2025, 10, 1), 3, 26667.0 },
                    { 311, new DateOnly(2025, 11, 1), 3, 32000.0 },
                    { 312, new DateOnly(2025, 12, 1), 3, 32000.0 },
                    { 401, new DateOnly(2025, 1, 1), 4, 12500.0 },
                    { 402, new DateOnly(2025, 2, 1), 4, 12500.0 },
                    { 403, new DateOnly(2025, 3, 1), 4, 12500.0 },
                    { 404, new DateOnly(2025, 4, 1), 4, 12500.0 },
                    { 405, new DateOnly(2025, 5, 1), 4, 12500.0 },
                    { 406, new DateOnly(2025, 6, 1), 4, 12500.0 },
                    { 407, new DateOnly(2025, 7, 1), 4, 12500.0 },
                    { 408, new DateOnly(2025, 8, 1), 4, 12500.0 },
                    { 409, new DateOnly(2025, 9, 1), 4, 12500.0 },
                    { 410, new DateOnly(2025, 10, 1), 4, 12500.0 },
                    { 411, new DateOnly(2025, 11, 1), 4, 12500.0 },
                    { 412, new DateOnly(2025, 12, 1), 4, 12500.0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_NreProductions_NreSourceId",
                table: "NreProductions",
                column: "NreSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_NreSources_Slug",
                table: "NreSources",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NreProductions");

            migrationBuilder.DropTable(
                name: "NreSources");
        }
    }
}
