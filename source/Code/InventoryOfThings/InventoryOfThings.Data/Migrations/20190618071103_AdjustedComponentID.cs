using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace InventoryOfThings.Data.Migrations
{
    public partial class AdjustedComponentID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Id",
                keyValue: new Guid("93d6d1ee-b996-478a-a590-c5f1a2cf8e68"));

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Id",
                keyValue: new Guid("ead6011e-6bec-4479-9537-1ba60594c3c4"));

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "Description", "Discriminator", "Name", "ParentId", "QR", "ShortDescription", "Amount", "IsAvailable", "IsWorking", "Picture" },
                values: new object[] { new Guid("21a3a668-aafb-4967-8b31-1f796df32190"), "long description", "Product", "RaspberryPi", null, "1234", "short description", 1, true, true, null });

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "Description", "Discriminator", "Name", "ParentId", "QR", "ShortDescription", "Amount", "IsAvailable", "IsWorking", "Picture" },
                values: new object[] { new Guid("e74ee33b-086c-4032-a545-ff553e86a17d"), "long description2", "Product", "RaspberryPi2", null, "92362390432023", "short description2", 1, false, false, null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Id",
                keyValue: new Guid("21a3a668-aafb-4967-8b31-1f796df32190"));

            migrationBuilder.DeleteData(
                table: "Components",
                keyColumn: "Id",
                keyValue: new Guid("e74ee33b-086c-4032-a545-ff553e86a17d"));

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "Description", "Discriminator", "Name", "ParentId", "QR", "ShortDescription", "Amount", "IsAvailable", "IsWorking", "Picture" },
                values: new object[] { new Guid("93d6d1ee-b996-478a-a590-c5f1a2cf8e68"), "long description", "Product", "RaspberryPi", null, "1234", "short description", 1, true, true, null });

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "Description", "Discriminator", "Name", "ParentId", "QR", "ShortDescription", "Amount", "IsAvailable", "IsWorking", "Picture" },
                values: new object[] { new Guid("ead6011e-6bec-4479-9537-1ba60594c3c4"), "long description2", "Product", "RaspberryPi2", null, "92362390432023", "short description2", 1, false, false, null });
        }
    }
}
