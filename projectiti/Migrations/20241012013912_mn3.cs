using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projectiti.Migrations
{
    /// <inheritdoc />
    public partial class mn3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Details_Students_studentCollegeId",
                table: "Details");

            migrationBuilder.DropForeignKey(
                name: "FK_Masters_Students_StudentId",
                table: "Masters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Students",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Details_studentCollegeId",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "collegeid",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "studentCollegeId",
                table: "Details");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Students",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "CollegeId",
                table: "Students",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Students",
                table: "Students",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Masters_Students_StudentId",
                table: "Masters",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Masters_Students_StudentId",
                table: "Masters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Students",
                table: "Students");

            migrationBuilder.AlterColumn<int>(
                name: "CollegeId",
                table: "Students",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Students",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "collegeid",
                table: "Details",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "studentCollegeId",
                table: "Details",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Students",
                table: "Students",
                column: "CollegeId");

            migrationBuilder.CreateIndex(
                name: "IX_Details_studentCollegeId",
                table: "Details",
                column: "studentCollegeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Details_Students_studentCollegeId",
                table: "Details",
                column: "studentCollegeId",
                principalTable: "Students",
                principalColumn: "CollegeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Masters_Students_StudentId",
                table: "Masters",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "CollegeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
