using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NovaApi.Migrations
{
    /// <inheritdoc />
    public partial class ComentarioOneToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "55a1afae-d1ed-449d-a9ce-9a2a4ea96da9");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d736ac7e-9ddd-45ca-b789-446399062d56");

            migrationBuilder.AddColumn<string>(
                name: "AppUserId",
                table: "Comentarios",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "04bca07c-3fdd-4b90-a93d-33ea002df7e3", null, "User", "USER" },
                    { "f55a4f94-9f8c-44b7-881e-07a27af33e82", null, "Admin", "ADMIN" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comentarios_AppUserId",
                table: "Comentarios",
                column: "AppUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comentarios_AspNetUsers_AppUserId",
                table: "Comentarios",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comentarios_AspNetUsers_AppUserId",
                table: "Comentarios");

            migrationBuilder.DropIndex(
                name: "IX_Comentarios_AppUserId",
                table: "Comentarios");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "04bca07c-3fdd-4b90-a93d-33ea002df7e3");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f55a4f94-9f8c-44b7-881e-07a27af33e82");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "Comentarios");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "55a1afae-d1ed-449d-a9ce-9a2a4ea96da9", null, "User", "USER" },
                    { "d736ac7e-9ddd-45ca-b789-446399062d56", null, "Admin", "ADMIN" }
                });
        }
    }
}
