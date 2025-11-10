using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Application.Migrations
{
    /// <inheritdoc />
    public partial class FixedRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Borrowings_Readers_ReaderId",
                table: "Borrowings");

            migrationBuilder.DropForeignKey(
                name: "FK_Borrowings_Readers_ReaderId1",
                table: "Borrowings");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_ReaderId1",
                table: "Borrowings");

            migrationBuilder.DropColumn(
                name: "ReaderId1",
                table: "Borrowings");

            migrationBuilder.AddForeignKey(
                name: "FK_Borrowings_Readers_ReaderId",
                table: "Borrowings",
                column: "ReaderId",
                principalTable: "Readers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Borrowings_Readers_ReaderId",
                table: "Borrowings");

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
                name: "FK_Borrowings_Readers_ReaderId",
                table: "Borrowings",
                column: "ReaderId",
                principalTable: "Readers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Borrowings_Readers_ReaderId1",
                table: "Borrowings",
                column: "ReaderId1",
                principalTable: "Readers",
                principalColumn: "Id");
        }
    }
}
