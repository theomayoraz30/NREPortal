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
                name: "EnergyCategories",
                columns: table => new
                {
                    EnergyCategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    YearlyProductionKwh = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnergyCategories", x => x.EnergyCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "NreSources",
                columns: table => new
                {
                    NreSourceId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Slug = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Label = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NreSources", x => x.NreSourceId);
                });

            migrationBuilder.CreateTable(
                name: "PrivateInstallations",
                columns: table => new
                {
                    PrivateInstallationId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RegistrationNumber = table.Column<string>(type: "TEXT", maxLength: 7, nullable: true),
                    Street = table.Column<string>(type: "TEXT", nullable: false),
                    Number = table.Column<string>(type: "TEXT", nullable: false),
                    PostalCode = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    EnergyType = table.Column<string>(type: "TEXT", nullable: false),
                    IntegrationType = table.Column<string>(type: "TEXT", nullable: true),
                    PvCellType = table.Column<string>(type: "TEXT", nullable: true),
                    AzimuthDeg = table.Column<double>(type: "REAL", nullable: false),
                    TiltDeg = table.Column<double>(type: "REAL", nullable: false),
                    LengthM = table.Column<double>(type: "REAL", nullable: false),
                    WidthM = table.Column<double>(type: "REAL", nullable: false),
                    SurfaceM2 = table.Column<double>(type: "REAL", nullable: false),
                    PowerKw = table.Column<double>(type: "REAL", nullable: true),
                    YearlyProductionKwh = table.Column<double>(type: "REAL", nullable: true),
                    DeclaredAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrivateInstallations", x => x.PrivateInstallationId);
                });

            migrationBuilder.CreateTable(
                name: "NreInstallations",
                columns: table => new
                {
                    NreInstallationId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NreSourceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    LastUpdate = table.Column<DateOnly>(type: "TEXT", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "NreProductions",
                columns: table => new
                {
                    NreProductionId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NreSourceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Month = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    ProductionKwh = table.Column<double>(type: "REAL", nullable: false)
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
                table: "EnergyCategories",
                columns: new[] { "EnergyCategoryId", "Name", "YearlyProductionKwh" },
                values: new object[,]
                {
                    { 1, "Hydraulique au fil de l'eau", 85000000.0 },
                    { 2, "Hydraulique à accumulation", 130000000.0 }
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
                name: "IX_NreInstallations_NreSourceId",
                table: "NreInstallations",
                column: "NreSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_NreProductions_NreSourceId",
                table: "NreProductions",
                column: "NreSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_NreSources_Slug",
                table: "NreSources",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrivateInstallations_RegistrationNumber",
                table: "PrivateInstallations",
                column: "RegistrationNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnergyCategories");

            migrationBuilder.DropTable(
                name: "NreInstallations");

            migrationBuilder.DropTable(
                name: "NreProductions");

            migrationBuilder.DropTable(
                name: "PrivateInstallations");

            migrationBuilder.DropTable(
                name: "NreSources");
        }
    }
}
