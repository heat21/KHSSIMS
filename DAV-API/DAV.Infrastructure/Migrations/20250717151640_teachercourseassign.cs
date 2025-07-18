using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class teachercourseassign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_CurriculumCourses_CurriculumCourseId",
                table: "Assessments");

            migrationBuilder.RenameColumn(
                name: "CurriculumCourseId",
                table: "Assessments",
                newName: "TeacherCourseAssignId");

            migrationBuilder.RenameIndex(
                name: "IX_Assessments_CurriculumCourseId",
                table: "Assessments",
                newName: "IX_Assessments_TeacherCourseAssignId");

            migrationBuilder.AlterColumn<int>(
                name: "AssessmentTypeId",
                table: "Assessments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "FixedAssessmentDescription",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "GradeLevel",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsFixedAssessment",
                table: "Assessments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentBioId",
                table: "Assessments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalMarks",
                table: "Assessments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Teacher",
                columns: table => new
                {
                    TeacherId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teacher", x => x.TeacherId);
                });

            migrationBuilder.CreateTable(
                name: "TeacherCourseAssign",
                columns: table => new
                {
                    TeacherCourseAssignId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    SemesterId = table.Column<int>(type: "int", nullable: false),
                    CurriculumCourseId = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    TeacherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GradeLevelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SemesterName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherCourseAssign", x => x.TeacherCourseAssignId);
                    table.ForeignKey(
                        name: "FK_TeacherCourseAssign_CurriculumCourses_CurriculumCourseId",
                        column: x => x.CurriculumCourseId,
                        principalTable: "CurriculumCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherCourseAssign_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherCourseAssign_Semesters_SemesterId",
                        column: x => x.SemesterId,
                        principalTable: "Semesters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherCourseAssign_Teacher_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teacher",
                        principalColumn: "TeacherId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCourseAssign_CurriculumCourseId",
                table: "TeacherCourseAssign",
                column: "CurriculumCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCourseAssign_SectionId",
                table: "TeacherCourseAssign",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCourseAssign_SemesterId",
                table: "TeacherCourseAssign",
                column: "SemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCourseAssign_TeacherId",
                table: "TeacherCourseAssign",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_TeacherCourseAssign_TeacherCourseAssignId",
                table: "Assessments",
                column: "TeacherCourseAssignId",
                principalTable: "TeacherCourseAssign",
                principalColumn: "TeacherCourseAssignId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_TeacherCourseAssign_TeacherCourseAssignId",
                table: "Assessments");

            migrationBuilder.DropTable(
                name: "TeacherCourseAssign");

            migrationBuilder.DropTable(
                name: "Teacher");

            migrationBuilder.DropColumn(
                name: "FixedAssessmentDescription",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "GradeLevel",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "IsFixedAssessment",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "StudentBioId",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "TotalMarks",
                table: "Assessments");

            migrationBuilder.RenameColumn(
                name: "TeacherCourseAssignId",
                table: "Assessments",
                newName: "CurriculumCourseId");

            migrationBuilder.RenameIndex(
                name: "IX_Assessments_TeacherCourseAssignId",
                table: "Assessments",
                newName: "IX_Assessments_CurriculumCourseId");

            migrationBuilder.AlterColumn<int>(
                name: "AssessmentTypeId",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_CurriculumCourses_CurriculumCourseId",
                table: "Assessments",
                column: "CurriculumCourseId",
                principalTable: "CurriculumCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
