using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SeamLessTodoAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedTodoTableAndAddedWeatherTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToDos_Categories_CategoryId",
                table: "ToDos");

            migrationBuilder.DropForeignKey(
                name: "FK_ToDos_Locations_LocationId",
                table: "ToDos");

            migrationBuilder.AlterColumn<int>(
                name: "LocationId",
                table: "ToDos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "ToDos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "TransID",
                table: "ToDos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "WeatherId",
                table: "ToDos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "weathers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Temperature = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_weathers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ToDos_WeatherId",
                table: "ToDos",
                column: "WeatherId");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDos_Categories_CategoryId",
                table: "ToDos",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDos_Locations_LocationId",
                table: "ToDos",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDos_weathers_WeatherId",
                table: "ToDos",
                column: "WeatherId",
                principalTable: "weathers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToDos_Categories_CategoryId",
                table: "ToDos");

            migrationBuilder.DropForeignKey(
                name: "FK_ToDos_Locations_LocationId",
                table: "ToDos");

            migrationBuilder.DropForeignKey(
                name: "FK_ToDos_weathers_WeatherId",
                table: "ToDos");

            migrationBuilder.DropTable(
                name: "weathers");

            migrationBuilder.DropIndex(
                name: "IX_ToDos_WeatherId",
                table: "ToDos");

            migrationBuilder.DropColumn(
                name: "TransID",
                table: "ToDos");

            migrationBuilder.DropColumn(
                name: "WeatherId",
                table: "ToDos");

            migrationBuilder.AlterColumn<int>(
                name: "LocationId",
                table: "ToDos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "ToDos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ToDos_Categories_CategoryId",
                table: "ToDos",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ToDos_Locations_LocationId",
                table: "ToDos",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
