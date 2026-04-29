using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartSystemApi.Migrations
{
    /// <inheritdoc />
    public partial class ThresholdInven : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Inventory",
                table: "Inventory");

            migrationBuilder.RenameColumn(
                name: "PartNumber",
                table: "Inventory",
                newName: "partNumber");

            migrationBuilder.AlterColumn<int>(
                name: "partNumber",
                table: "Inventory",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "PartNumber",
                table: "Inventory",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "Threshold",
                table: "Inventory",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Inventory",
                table: "Inventory",
                column: "PartNumber");

            migrationBuilder.CreateTable(
                name: "Part",
                columns: table => new
                {
                    Number = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Weight = table.Column<float>(type: "real", nullable: false),
                    PictureUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Part", x => x.Number);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inventory_partNumber",
                table: "Inventory",
                column: "partNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventory_Part_partNumber",
                table: "Inventory",
                column: "partNumber",
                principalTable: "Part",
                principalColumn: "Number",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventory_Part_partNumber",
                table: "Inventory");

            migrationBuilder.DropTable(
                name: "Part");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Inventory",
                table: "Inventory");

            migrationBuilder.DropIndex(
                name: "IX_Inventory_partNumber",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "PartNumber",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "Threshold",
                table: "Inventory");

            migrationBuilder.RenameColumn(
                name: "partNumber",
                table: "Inventory",
                newName: "PartNumber");

            migrationBuilder.AlterColumn<int>(
                name: "PartNumber",
                table: "Inventory",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Inventory",
                table: "Inventory",
                column: "PartNumber");
        }
    }
}
