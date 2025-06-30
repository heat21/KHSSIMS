using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PaymentOrderRemoveCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PaymentOrder_PaymentOrderTypeId",
                table: "PaymentOrder",
                column: "PaymentOrderTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentOrder_PaymentOrderType_PaymentOrderTypeId",
                table: "PaymentOrder",
                column: "PaymentOrderTypeId",
                principalTable: "PaymentOrderType",
                principalColumn: "PaymentOrderTypeId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentOrder_PaymentOrderType_PaymentOrderTypeId",
                table: "PaymentOrder");

            migrationBuilder.DropIndex(
                name: "IX_PaymentOrder_PaymentOrderTypeId",
                table: "PaymentOrder");
        }
    }
}
