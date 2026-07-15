using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SportsLeagueManagementSystem_CPL.Data;

#nullable disable

namespace SportsLeagueManagementSystem_CPL.Migrations
{
    [DbContext(typeof(CPLDbContext))]
    [Migration("20260713120000_AddPaymentMethod")]
    public partial class AddPaymentMethod : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add PaymentMethod column to TicketBookings with default empty string to satisfy existing rows
            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "TicketBookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "TicketBookings");
        }
    }
}
