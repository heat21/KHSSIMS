using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Material",
                table: "TrainingCenterRegistration",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ManPower",
                table: "TrainingCenterRegistration",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "AreaOfWork",
                table: "TrainingCenterRegistration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TCFile",
                table: "TrainingCenterRegistration",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AreaOfWork",
                table: "TrainingCenterRegistration");

            migrationBuilder.DropColumn(
                name: "TCFile",
                table: "TrainingCenterRegistration");

            migrationBuilder.AlterColumn<string>(
                name: "Material",
                table: "TrainingCenterRegistration",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ManPower",
                table: "TrainingCenterRegistration",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
