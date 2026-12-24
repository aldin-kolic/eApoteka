using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBoxesAndInsulinUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Dosage",
                table: "TherapyItems",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AddColumn<int>(
                name: "BoxesNeeded",
                table: "TherapyItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UnitsPerPiece",
                table: "Medicines",
                type: "int",
                nullable: true);

            // EXEC: u SQL skripti kolona dodana iznad još ne postoji kad se blok provjerava
            // Seeder ne mijenja lijekove koji već postoje, pa inzulinima ovdje upisujemo broj jedinica u penu
            migrationBuilder.Sql(@"EXEC(N'
                UPDATE Medicines
                SET UnitsPerPiece = CASE WHEN Name = N''Toujeo 300 j./ml'' THEN 450 ELSE 300 END
                WHERE Name IN (N''Humulin R 100 i.j./ml'', N''NovoRapid FlexPen 100 j./ml'', N''Lantus 100 j./ml'',
                               N''Toujeo 300 j./ml'', N''Tresiba 100 i.j./ml'');')");

            // Već propisane terapije (doziranje je do sada uvijek bilo oblika '1-0-1'); isto pravilo kao BoxCalculator
            migrationBuilder.Sql(@"EXEC(N'
                UPDATE i
                SET BoxesNeeded = CEILING(
                    (CAST(SUBSTRING(i.Dosage, 1, 1) AS int) + CAST(SUBSTRING(i.Dosage, 3, 1) AS int) + CAST(SUBSTRING(i.Dosage, 5, 1) AS int))
                    * t.DurationDays * 1.0 / (m.PackageSize * ISNULL(m.UnitsPerPiece, 1)))
                FROM TherapyItems i
                JOIN Therapies t ON t.Id = i.TherapyId
                JOIN Medicines m ON m.Id = i.MedicineId;')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BoxesNeeded",
                table: "TherapyItems");

            migrationBuilder.DropColumn(
                name: "UnitsPerPiece",
                table: "Medicines");

            migrationBuilder.AlterColumn<string>(
                name: "Dosage",
                table: "TherapyItems",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(8)",
                oldMaxLength: 8);
        }
    }
}
