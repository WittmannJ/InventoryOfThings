using Microsoft.EntityFrameworkCore.Migrations;

namespace InventoryOfThings.Data.Migrations
{
    public partial class adminuser2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "UserId", "RoleId" },
                keyValues: new object[] { "a18be9c0-aa65-4af8-bd17-00bd9344e575", "a18be9c0-aa65-4af8-bd17-00bd9344e575" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "d03307eb-6d09-4d1a-abcd-8dbc56db8f47", "a12de48a-0277-4119-88b7-ab2eede41ce8", "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "da7e78db-1941-434b-8947-68896e03e8ab", "e064324b-6e09-4ef0-962d-a95d9a8cb6bb", "User", "USER" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "e2ea3b80-c8f9-4282-b8ca-e5311d9f0f44", 0, "e5eadac5-736b-4554-82f3-440b1871def5", "tester@test.com", true, false, null, "TESTER@TEST.COM", "TESTER", "AQAAAAEAACcQAAAAECb9pSCvUohaqacTIaksmV00fm+1UbycScNIPRhwfAMUhr2I7iENiwta62rgnVElxQ==", "123456789", false, "b133820b-d2ad-4589-b80a-6a6a5ebe6b76", false, "tester" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d03307eb-6d09-4d1a-abcd-8dbc56db8f47");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "da7e78db-1941-434b-8947-68896e03e8ab");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "e2ea3b80-c8f9-4282-b8ca-e5311d9f0f44");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "a18be9c0-aa65-4af8-bd17-00bd9344e575", "a1ed30ee-38ff-4d55-b045-52f263c51ca7", "admin", "admin" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "a18be9c0-aa65-4af8-bd17-00bd9344e575", 0, "d8bd8ff2-6927-44d9-8253-c33aa2ed5fec", "some-admin-email@nonce.fake", true, false, null, "some-admin-email@nonce.fake", "admin", "AQAAAAEAACcQAAAAEIy30P5W9yALeZUnrUdISgsib0tMwZ3zO4lyWWMHernq5EPHKhftcNOkwgSHjthcRQ==", null, false, "", false, "admin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" },
                values: new object[] { "a18be9c0-aa65-4af8-bd17-00bd9344e575", "a18be9c0-aa65-4af8-bd17-00bd9344e575" });
        }
    }
}
