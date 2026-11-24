using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace STEMApp.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentCourseAccessAndAdminFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentCourseAccesses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GrantedByAdminId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GrantedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentCourseAccesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentCourseAccesses_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentCourseAccesses_Users_GrantedByAdminId",
                        column: x => x.GrantedByAdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentCourseAccesses_Users_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseAccesses_CourseId",
                table: "StudentCourseAccesses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseAccesses_GrantedByAdminId",
                table: "StudentCourseAccesses",
                column: "GrantedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourseAccesses_StudentId_CourseId",
                table: "StudentCourseAccesses",
                columns: new[] { "StudentId", "CourseId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentCourseAccesses");
        }
    }
}
