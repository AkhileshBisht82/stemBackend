using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace STEMApp.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentSchoolInformation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SchoolAddress",
                table: "Users",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolName",
                table: "Users",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SchoolAddress",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SchoolName",
                table: "Users");
        }
    }
}
