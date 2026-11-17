using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NREPortal.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddPrivateInstallations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrivateInstallations",
                columns: table => new
                {
                    PrivateInstallationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnergyType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IntegrationType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PvCellType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AzimuthDeg = table.Column<double>(type: "float", nullable: false),
                    TiltDeg = table.Column<double>(type: "float", nullable: false),
                    LengthM = table.Column<double>(type: "float", nullable: false),
                    WidthM = table.Column<double>(type: "float", nullable: false),
                    SurfaceM2 = table.Column<double>(type: "float", nullable: false),
                    PowerKw = table.Column<double>(type: "float", nullable: true),
                    YearlyProductionKwh = table.Column<double>(type: "float", nullable: true),
                    DeclaredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrivateInstallations", x => x.PrivateInstallationId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrivateInstallations");
        }
    }
}
