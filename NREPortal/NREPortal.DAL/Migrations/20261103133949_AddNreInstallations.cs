using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NREPortal.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddNreInstallations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NreInstallations",
                columns: table => new
                {
                    NreInstallationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NreSourceId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastUpdate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NreInstallations", x => x.NreInstallationId);
                    table.ForeignKey(
                        name: "FK_NreInstallations_NreSources_NreSourceId",
                        column: x => x.NreSourceId,
                        principalTable: "NreSources",
                        principalColumn: "NreSourceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "NreInstallations",
                columns: new[] { "NreInstallationId", "Description", "LastUpdate", "Latitude", "Longitude", "Name", "NreSourceId" },
                values: new object[,]
                {
                    { 1, "Panneaux monocristallins intégrés à la toiture d'une école.", new DateOnly(2026, 9, 15), 46.2331, 7.3605999999999998, "Toiture école primaire", 1 },
                    { 2, "Installation privée de 12 kWc orientée plein sud.", new DateOnly(2026, 10, 20), 46.101999999999997, 7.0735000000000001, "Villa familiale", 1 },
                    { 3, "Turbine installée sur la conduite d'eau potable communale.", new DateOnly(2026, 6, 30), 46.311, 7.9889999999999999, "Turbinage eau potable", 2 },
                    { 4, "Roue à aubes modernisée raccordée au réseau.", new DateOnly(2026, 5, 18), 46.255000000000003, 6.9541000000000004, "Ancien moulin rénové", 2 },
                    { 5, "Grande éolienne profitant du vent de la vallée du Rhône.", new DateOnly(2026, 10, 5), 46.115000000000002, 7.1349999999999998, "Éolienne de plaine", 3 },
                    { 6, "Éoliennes adaptées aux conditions de haute montagne.", new DateOnly(2026, 4, 22), 46.457000000000001, 8.3770000000000007, "Parc éolien d'altitude", 3 },
                    { 7, "Méthanisation du fumier et des déchets verts de l'exploitation.", new DateOnly(2026, 9, 28), 46.219999999999999, 7.2999999999999998, "Ferme biogaz", 4 },
                    { 8, "Valorisation du biogaz issu du traitement des boues.", new DateOnly(2026, 3, 9), 46.295000000000002, 7.8799999999999999, "Station d'épuration", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_NreInstallations_NreSourceId",
                table: "NreInstallations",
                column: "NreSourceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NreInstallations");
        }
    }
}
