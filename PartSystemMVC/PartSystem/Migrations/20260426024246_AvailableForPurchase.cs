using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartSystem.Migrations
{
    /// <inheritdoc />
    public partial class AvailableForPurchase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventory_Warehouses_WarehouseName",
                table: "Inventory");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Inventory",
                table: "Inventory");

            migrationBuilder.DropIndex(
                name: "IX_Inventory_WarehouseName",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "WarehouseName",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "Threshold",
                table: "Inventory");

            migrationBuilder.AlterColumn<int>(
                name: "PartNum",
                table: "Inventory",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Inventory",
                table: "Inventory",
                column: "PartNum");

            migrationBuilder.CreateTable(
                name: "AvailableForPurchase",
                columns: table => new
                {
                    PartNum = table.Column<int>(type: "INTEGER", nullable: false),
                    partNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Threshold = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "FK_AvailableForPurchase_Part_partNumber",
                        column: x => x.partNumber,
                        principalTable: "Part",
                        principalColumn: "Number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AvailableForPurchase_partNumber",
                table: "AvailableForPurchase",
                column: "partNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AvailableForPurchase");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Inventory",
                table: "Inventory");

            migrationBuilder.AlterColumn<int>(
                name: "PartNum",
                table: "Inventory",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<string>(
                name: "WarehouseName",
                table: "Inventory",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Threshold",
                table: "Inventory",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Inventory",
                table: "Inventory",
                columns: new[] { "PartNum", "WarehouseName" });

            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    PostalCode = table.Column<int>(type: "INTEGER", nullable: false),
                    State = table.Column<string>(type: "TEXT", nullable: false),
                    Street = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Name);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inventory_WarehouseName",
                table: "Inventory",
                column: "WarehouseName");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventory_Warehouses_WarehouseName",
                table: "Inventory",
                column: "WarehouseName",
                principalTable: "Warehouses",
                principalColumn: "Name",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
