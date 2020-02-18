using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace InventoryOfThings.Data.Migrations
{
    public partial class AddedNewFieldCalledLastCheckedOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastCheckedOn",
                table: "Products",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastCheckedOn",
                table: "Products");
        }
    }
}
