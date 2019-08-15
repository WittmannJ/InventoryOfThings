using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace InventoryOfThings.Data.Migrations
{
    public partial class InitialDBSetup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Components",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    ShortDescription = table.Column<string>(nullable: true),
                    QR = table.Column<string>(nullable: true),
                    ParentId = table.Column<Guid>(nullable: true),
                    Discriminator = table.Column<string>(nullable: false),
                    IsWorking = table.Column<bool>(nullable: true),
                    IsAvailable = table.Column<bool>(nullable: true),
                    Amount = table.Column<int>(nullable: true),
                    Picture = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Components", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Components_Components_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "Description", "Discriminator", "Name", "ParentId", "QR", "ShortDescription", "Amount", "IsAvailable", "IsWorking", "Picture" },
                values: new object[] { new Guid("93d6d1ee-b996-478a-a590-c5f1a2cf8e68"), "long description", "Product", "RaspberryPi", null, "1234", "short description", 1, true, true, null });

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "Description", "Discriminator", "Name", "ParentId", "QR", "ShortDescription", "Amount", "IsAvailable", "IsWorking", "Picture" },
                values: new object[] { new Guid("ead6011e-6bec-4479-9537-1ba60594c3c4"), "long description2", "Product", "RaspberryPi2", null, "92362390432023", "short description2", 1, false, false, null });

            migrationBuilder.CreateIndex(
                name: "IX_Components_ParentId",
                table: "Components",
                column: "ParentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Components");
        }
    }
}
