using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PaymentMdlsModf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentFee",
                table: "PaymentOrder");

            migrationBuilder.RenameColumn(
                name: "VehicleRegistrationId",
                table: "PaymentOrder",
                newName: "SourceId");

            migrationBuilder.RenameColumn(
                name: "PaymentOrderStatus",
                table: "PaymentOrder",
                newName: "IsPaid");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "PaymentOrder",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "PaymentOrder",
                type: "datetime2",
                nullable: true,
                defaultValue: new DateTime(2024, 8, 6, 12, 32, 0, 125, DateTimeKind.Local).AddTicks(306));

            migrationBuilder.AddColumn<int>(
                name: "PaymentCategory",
                table: "PaymentOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PaymentOrderDetail",
                columns: table => new
                {
                    PaymentOrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentOrderTypeId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentOrderId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentOrderDetail", x => x.PaymentOrderDetailId);
                    table.ForeignKey(
                        name: "FK_PaymentOrderDetail_PaymentOrder_PaymentOrderId",
                        column: x => x.PaymentOrderId,
                        principalTable: "PaymentOrder",
                        principalColumn: "PaymentOrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentOrderDetail_PaymentOrderId",
                table: "PaymentOrderDetail",
                column: "PaymentOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PaymentOrderDetail");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "PaymentOrder");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "PaymentOrder");

            migrationBuilder.DropColumn(
                name: "PaymentCategory",
                table: "PaymentOrder");

            migrationBuilder.RenameColumn(
                name: "SourceId",
                table: "PaymentOrder",
                newName: "VehicleRegistrationId");

            migrationBuilder.RenameColumn(
                name: "IsPaid",
                table: "PaymentOrder",
                newName: "PaymentOrderStatus");

            migrationBuilder.AddColumn<decimal>(
                name: "PaymentFee",
                table: "PaymentOrder",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
