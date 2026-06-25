using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsLeagueManagementSystem_CPL.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "Players",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BattingStyle",
                table: "Players",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BowlingStyle",
                table: "Players",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ContractEndDate",
                table: "Players",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ContractStartDate",
                table: "Players",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "ContractValue",
                table: "Players",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "Players",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "BattingStyle",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "BowlingStyle",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ContractEndDate",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ContractStartDate",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ContractValue",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Nationality",
                table: "Players");
        }
    }
}
