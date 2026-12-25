using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTherapyQrCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "QrCode",
                table: "Therapies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Postojeće terapije su dobile isti (prazan) kod, pa svakoj dajemo svoj prije jedinstvenog indeksa.
            // EXEC: u SQL skripti kolona dodana iznad još ne postoji kad se blok provjerava
            migrationBuilder.Sql("EXEC(N'UPDATE Therapies SET QrCode = NEWID();')");

            migrationBuilder.CreateIndex(
                name: "IX_Therapies_QrCode",
                table: "Therapies",
                column: "QrCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Therapies_QrCode",
                table: "Therapies");

            migrationBuilder.DropColumn(
                name: "QrCode",
                table: "Therapies");
        }
    }
}
