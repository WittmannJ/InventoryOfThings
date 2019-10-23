using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace InventoryOfThings.Data.Migrations
{
    public partial class InitialDbSchema : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Containers",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    ShortDescription = table.Column<string>(nullable: true),
                    QR = table.Column<Guid>(nullable: true),
                    ParentID = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Containers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Containers_Containers_ParentID",
                        column: x => x.ParentID,
                        principalTable: "Containers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    ShortDescription = table.Column<string>(nullable: true),
                    IsWorking = table.Column<bool>(nullable: false),
                    IsAvailable = table.Column<bool>(nullable: false),
                    Amount = table.Column<int>(nullable: true),
                    Picture = table.Column<string>(nullable: true),
                    QR = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContainerProducts",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(nullable: false),
                    ContainerId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContainerProducts", x => new { x.ContainerId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_ContainerProducts_Containers_ContainerId",
                        column: x => x.ContainerId,
                        principalTable: "Containers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContainerProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Containers",
                columns: new[] { "Id", "Description", "Name", "ParentID", "QR", "ShortDescription" },
                values: new object[] { new Guid("b5603131-e8fc-49de-bd26-c327618a0411"), "bla", "Schrank1", null, null, "blub" });

            migrationBuilder.InsertData(
                table: "Containers",
                columns: new[] { "Id", "Description", "Name", "ParentID", "QR", "ShortDescription" },
                values: new object[] { new Guid("c33a5a49-9e03-4704-9303-a33fbd42a526"), "Regalfach1 Kommentar", "Regalfach1", new Guid("b5603131-e8fc-49de-bd26-c327618a0411"), null, "Kurzer Regalfach1 Kommentar" });

            migrationBuilder.InsertData(
                table: "Containers",
                columns: new[] { "Id", "Description", "Name", "ParentID", "QR", "ShortDescription" },
                values: new object[] { new Guid("6d860242-5cb8-4cfb-a2f9-44f5023184b5"), "Regalfach2 Kommentar", "Regalfach2", new Guid("b5603131-e8fc-49de-bd26-c327618a0411"), null, "Kurzer Regalfach2 Kommentar" });

            migrationBuilder.InsertData(
                table: "Containers",
                columns: new[] { "Id", "Description", "Name", "ParentID", "QR", "ShortDescription" },
                values: new object[] { new Guid("491870ed-e655-47ce-98e6-da4e6d3dcb51"), "Regalfach3 Kommentar", "Regalfach3", new Guid("b5603131-e8fc-49de-bd26-c327618a0411"), null, "Kurzer Regalfach3 Kommentar" });

            migrationBuilder.CreateIndex(
                name: "IX_ContainerProducts_ProductId",
                table: "ContainerProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Containers_ParentID",
                table: "Containers",
                column: "ParentID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContainerProducts");

            migrationBuilder.DropTable(
                name: "Containers");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
