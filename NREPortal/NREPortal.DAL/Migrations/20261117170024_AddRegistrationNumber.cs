using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NREPortal.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RegistrationNumber",
                table: "PrivateInstallations",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrivateInstallations_RegistrationNumber",
                table: "PrivateInstallations",
                column: "RegistrationNumber",
                unique: true,
                filter: "[RegistrationNumber] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PrivateInstallations_RegistrationNumber",
                table: "PrivateInstallations");

            migrationBuilder.DropColumn(
                name: "RegistrationNumber",
                table: "PrivateInstallations");
        }
    }
}
