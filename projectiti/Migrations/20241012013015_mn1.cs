using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projectiti.Migrations
{
    /// <inheritdoc />
    public partial class mn1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Details_Books_studentId",
                table: "Details");

            migrationBuilder.AddForeignKey(
                name: "FK_Details_Students_studentId",
                table: "Details",
                column: "studentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Details_Students_studentId",
                table: "Details");

            migrationBuilder.AddForeignKey(
                name: "FK_Details_Books_studentId",
                table: "Details",
                column: "studentId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
