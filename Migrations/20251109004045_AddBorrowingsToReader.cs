using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Application.Migrations
{
    /// <inheritdoc />
    public partial class AddBorrowingsToReader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReaderId1",
                table: "Borrowings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_ReaderId1",
                table: "Borrowings",
                column: "ReaderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Borrowings_Readers_ReaderId1",
                table: "Borrowings",
                column: "ReaderId1",
                principalTable: "Readers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Borrowings_Readers_ReaderId1",
                table: "Borrowings");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_ReaderId1",
                table: "Borrowings");

            migrationBuilder.DropColumn(
                name: "ReaderId1",
                table: "Borrowings");
        }
    }
}
