using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixPurchaseable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "PartNum",
                table: "AvailableForPurchase",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AvailableForPurchase",
                table: "AvailableForPurchase",
                column: "PartNum");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AvailableForPurchase",
                table: "AvailableForPurchase");

            migrationBuilder.AlterColumn<int>(
                name: "PartNum",
                table: "AvailableForPurchase",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);
        }
    }
}
