using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PaymentSubCategoryOptionIntgr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PaymentSubCategory",
                table: "PaymentOrderType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PaymentSubCategory",
                table: "PaymentOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SubSourceId",
                table: "PaymentOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentSubCategory",
                table: "PaymentOrderType");

            migrationBuilder.DropColumn(
                name: "PaymentSubCategory",
                table: "PaymentOrder");

            migrationBuilder.DropColumn(
                name: "SubSourceId",
                table: "PaymentOrder");
        }
    }
}
