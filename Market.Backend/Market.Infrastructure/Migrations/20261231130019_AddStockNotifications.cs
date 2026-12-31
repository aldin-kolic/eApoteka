using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStockNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MedicineId",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StockBatchId",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_MedicineId",
                table: "Notifications",
                column: "MedicineId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_StockBatchId",
                table: "Notifications",
                column: "StockBatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Medicines_MedicineId",
                table: "Notifications",
                column: "MedicineId",
                principalTable: "Medicines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_StockBatches_StockBatchId",
                table: "Notifications",
                column: "StockBatchId",
                principalTable: "StockBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Medicines_MedicineId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_StockBatches_StockBatchId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_MedicineId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_StockBatchId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "MedicineId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "StockBatchId",
                table: "Notifications");
        }
    }
}
