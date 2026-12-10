using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IP_G04_API.Migrations
{
    /// <inheritdoc />
    public partial class AddExpectedPickupDateToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedPickupDate",
                table: "Orders",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpectedPickupDate",
                table: "Orders");
        }
    }
}
