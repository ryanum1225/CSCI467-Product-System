using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartSystem.Migrations
{
    /// <inheritdoc />
    public partial class BracketPkChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartsOrdered_Orders_OrderId1",
                table: "PartsOrdered");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PartsOrdered",
                table: "PartsOrdered");

            migrationBuilder.DropIndex(
                name: "IX_PartsOrdered_OrderId1",
                table: "PartsOrdered");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Brackets",
                table: "Brackets");

            migrationBuilder.DropColumn(
                name: "OrderId1",
                table: "PartsOrdered");

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "PartsOrdered",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Brackets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PartsOrdered",
                table: "PartsOrdered",
                columns: new[] { "OrderId", "PartNum" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Brackets",
                table: "Brackets",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PartsOrdered_Orders_OrderId",
                table: "PartsOrdered",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.DropPrimaryKey(
                name: "PK_Brackets",
                table: "Brackets");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Brackets");

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "PartsOrdered",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<int>(
                name: "OrderId1",
                table: "PartsOrdered",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PartsOrdered",
                table: "PartsOrdered",
                column: "OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Brackets",
                table: "Brackets",
                column: "MinWeight");

            migrationBuilder.CreateIndex(
                name: "IX_PartsOrdered_OrderId1",
                table: "PartsOrdered",
                column: "OrderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_PartsOrdered_Orders_OrderId1",
                table: "PartsOrdered",
                column: "OrderId1",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
