using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class gradelevel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourseAssign_CurriculumCourses_CurriculumCourseId",
                table: "TeacherCourseAssign");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourseAssign_Sections_SectionId",
                table: "TeacherCourseAssign");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourseAssign_Semesters_SemesterId",
                table: "TeacherCourseAssign");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourseAssign_Teacher_TeacherId",
                table: "TeacherCourseAssign");

            migrationBuilder.AddColumn<int>(
                name: "GradeLevel",
                table: "TeacherCourseAssign",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "FixedAssessmentDescription",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourseAssign_CurriculumCourses_CurriculumCourseId",
                table: "TeacherCourseAssign",
                column: "CurriculumCourseId",
                principalTable: "CurriculumCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourseAssign_Sections_SectionId",
                table: "TeacherCourseAssign",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourseAssign_Semesters_SemesterId",
                table: "TeacherCourseAssign",
                column: "SemesterId",
                principalTable: "Semesters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourseAssign_Teacher_TeacherId",
                table: "TeacherCourseAssign",
                column: "TeacherId",
                principalTable: "Teacher",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourseAssign_CurriculumCourses_CurriculumCourseId",
                table: "TeacherCourseAssign");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourseAssign_Sections_SectionId",
                table: "TeacherCourseAssign");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourseAssign_Semesters_SemesterId",
                table: "TeacherCourseAssign");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourseAssign_Teacher_TeacherId",
                table: "TeacherCourseAssign");

            migrationBuilder.DropColumn(
                name: "GradeLevel",
                table: "TeacherCourseAssign");

            migrationBuilder.AlterColumn<string>(
                name: "FixedAssessmentDescription",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourseAssign_CurriculumCourses_CurriculumCourseId",
                table: "TeacherCourseAssign",
                column: "CurriculumCourseId",
                principalTable: "CurriculumCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourseAssign_Sections_SectionId",
                table: "TeacherCourseAssign",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourseAssign_Semesters_SemesterId",
                table: "TeacherCourseAssign",
                column: "SemesterId",
                principalTable: "Semesters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourseAssign_Teacher_TeacherId",
                table: "TeacherCourseAssign",
                column: "TeacherId",
                principalTable: "Teacher",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
