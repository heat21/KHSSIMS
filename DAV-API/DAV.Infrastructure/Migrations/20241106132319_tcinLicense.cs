using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class tcinLicense : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "TransferedDay",
            //    table: "License");

            //migrationBuilder.DropColumn(
            //    name: "TransferedMonth",
            //    table: "License");

            //migrationBuilder.DropColumn(
            //    name: "TransferedYear",
            //    table: "License");

            migrationBuilder.AddColumn<int>(
                name: "TrainingCenterId",
                table: "License",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TrainingCenterId",
                table: "License");

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferedDay",
                table: "License",
                type: "datetime2",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferedMonth",
                table: "License",
                type: "datetime2",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferedYear",
                table: "License",
                type: "datetime2",
                maxLength: 50,
                nullable: true);
        }
    }
}
