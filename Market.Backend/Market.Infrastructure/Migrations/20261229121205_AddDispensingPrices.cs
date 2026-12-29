using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDispensingPrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalFullPrice",
                table: "Dispensings",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalToPay",
                table: "Dispensings",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PatientPays",
                table: "DispensingItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "DispensingItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // Izdavanja snimljena prije ove migracije nemaju cijenu: dobiju današnju iz šifarnika
            migrationBuilder.Sql("""
                UPDATE i
                SET i.UnitPrice = m.Price,
                    i.PatientPays = i.Quantity * CASE WHEN m.IsOnList = 1 THEN ISNULL(m.ParticipationAmount, 0) ELSE m.Price END
                FROM DispensingItems i
                JOIN Medicines m ON m.Id = i.MedicineId;
                """);

            migrationBuilder.Sql("""
                UPDATE d
                SET d.TotalFullPrice = s.FullPrice,
                    d.TotalToPay = s.ToPay
                FROM Dispensings d
                JOIN (
                    SELECT DispensingId, SUM(Quantity * UnitPrice) AS FullPrice, SUM(PatientPays) AS ToPay
                    FROM DispensingItems
                    WHERE IsDeleted = 0
                    GROUP BY DispensingId
                ) s ON s.DispensingId = d.Id;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalFullPrice",
                table: "Dispensings");

            migrationBuilder.DropColumn(
                name: "TotalToPay",
                table: "Dispensings");

            migrationBuilder.DropColumn(
                name: "PatientPays",
                table: "DispensingItems");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "DispensingItems");
        }
    }
}
