using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventory_Warehouses_WarehouseName",
                table: "Inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Customer_CustomerId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_PartsOrdered_Orders_OrderId",
                table: "PartsOrdered");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PartsOrdered",
                table: "PartsOrdered");

            migrationBuilder.DropIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Inventory_WarehouseName",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "WarehouseName",
                table: "Inventory");

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "PartsOrdered",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<int>(
                name: "OrderAuthNum",
                table: "PartsOrdered",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PartsOrdered",
                table: "PartsOrdered",
                columns: new[] { "OrderAuthNum", "PartNum" });

            migrationBuilder.CreateIndex(
                name: "IX_PartsOrdered_OrderId",
                table: "PartsOrdered",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_PartsOrdered_Orders_OrderId",
                table: "PartsOrdered",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartsOrdered_Orders_OrderId",
                table: "PartsOrdered");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PartsOrdered",
                table: "PartsOrdered");

            migrationBuilder.DropIndex(
                name: "IX_PartsOrdered_OrderId",
                table: "PartsOrdered");

            migrationBuilder.DropColumn(
                name: "OrderAuthNum",
                table: "PartsOrdered");

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "PartsOrdered",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "Orders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "WarehouseName",
                table: "Inventory",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PartsOrdered",
                table: "PartsOrdered",
                columns: new[] { "OrderId", "PartNum" });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    Contact = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Street = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.Id);
                });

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
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventory_WarehouseName",
                table: "Inventory",
                column: "WarehouseName");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventory_Warehouses_WarehouseName",
                table: "Inventory",
                column: "WarehouseName",
                principalTable: "Warehouses",
                principalColumn: "Name");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Customer_CustomerId",
                table: "Orders",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PartsOrdered_Orders_OrderId",
                table: "PartsOrdered",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
