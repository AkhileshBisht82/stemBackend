using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace STEMApp.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseActivationCodeIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ActivationCode",
                table: "Courses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_ActivationCode",
                table: "Courses",
                column: "ActivationCode",
                unique: true,
                filter: "[ActivationCode] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Courses_ActivationCode",
                table: "Courses");

            migrationBuilder.AlterColumn<string>(
                name: "ActivationCode",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
