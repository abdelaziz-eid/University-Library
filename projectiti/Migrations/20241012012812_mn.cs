using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projectiti.Migrations
{
    /// <inheritdoc />
    public partial class mn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "collegeid",
                table: "Details",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "studentId",
                table: "Details",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Details_studentId",
                table: "Details",
                column: "studentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Details_Books_studentId",
                table: "Details",
                column: "studentId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Details_Books_studentId",
                table: "Details");

            migrationBuilder.DropIndex(
                name: "IX_Details_studentId",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "collegeid",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "studentId",
                table: "Details");
        }
    }
}
