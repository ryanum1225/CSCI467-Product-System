using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateManyToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Warehouses_Inventory_QuantityPartNum",
                table: "Warehouses");

            migrationBuilder.DropIndex(
                name: "IX_Warehouses_QuantityPartNum",
                table: "Warehouses");

            migrationBuilder.DropColumn(
                name: "QuantityPartNum",
                table: "Warehouses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuantityPartNum",
                table: "Warehouses",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_QuantityPartNum",
                table: "Warehouses",
                column: "QuantityPartNum");

            migrationBuilder.AddForeignKey(
                name: "FK_Warehouses_Inventory_QuantityPartNum",
                table: "Warehouses",
                column: "QuantityPartNum",
                principalTable: "Inventory",
                principalColumn: "PartNum");
        }
    }
}
