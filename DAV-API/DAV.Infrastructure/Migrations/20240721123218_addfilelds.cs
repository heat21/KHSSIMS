using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfilelds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Owners_Kebele_KebeleId",
                table: "Owners");

            migrationBuilder.DropColumn(
                name: "ProfilePicture",
                table: "License");

            migrationBuilder.DropColumn(
                name: "ProfilePicture",
                table: "Applicant");

            migrationBuilder.RenameColumn(
                name: "Nationalty",
                table: "Applicant",
                newName: "Language");

            migrationBuilder.RenameColumn(
                name: "Education",
                table: "Applicant",
                newName: "EducationLevelId");

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "TrainingCenter",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "KebeleId",
                table: "Owners",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "GroupLocalName",
                table: "Owners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GroupName",
                table: "Owners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Photo",
                table: "License",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)");

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "License",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "ApplicantPhoto",
                table: "Applicant",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)");

            migrationBuilder.AddColumn<string>(
                name: "BirthPlace",
                table: "Applicant",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "Applicant",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "EducationLevel",
                columns: table => new
                {
                    EducationLevelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationLevel", x => x.EducationLevelId);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Owners_Kebele_KebeleId",
                table: "Owners",
                column: "KebeleId",
                principalTable: "Kebele",
                principalColumn: "KebeleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Owners_Kebele_KebeleId",
                table: "Owners");

            migrationBuilder.DropTable(
                name: "EducationLevel");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "TrainingCenter");

            migrationBuilder.DropColumn(
                name: "GroupLocalName",
                table: "Owners");

            migrationBuilder.DropColumn(
                name: "GroupName",
                table: "Owners");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "License");

            migrationBuilder.DropColumn(
                name: "BirthPlace",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "Applicant");

            migrationBuilder.RenameColumn(
                name: "Language",
                table: "Applicant",
                newName: "Nationalty");

            migrationBuilder.RenameColumn(
                name: "EducationLevelId",
                table: "Applicant",
                newName: "Education");

            migrationBuilder.AlterColumn<int>(
                name: "KebeleId",
                table: "Owners",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "Photo",
                table: "License",
                type: "varbinary(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "ProfilePicture",
                table: "License",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ApplicantPhoto",
                table: "Applicant",
                type: "varbinary(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "ProfilePicture",
                table: "Applicant",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Owners_Kebele_KebeleId",
                table: "Owners",
                column: "KebeleId",
                principalTable: "Kebele",
                principalColumn: "KebeleId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
