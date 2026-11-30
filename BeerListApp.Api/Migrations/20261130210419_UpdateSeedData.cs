using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BeerListApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Beers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "29a69b83-dfa9-47a6-a7cb-b18dfaa1a001", "admin-role-v1", "Admin", "ADMIN" },
                    { "29a69b83-dfa9-47a6-a7cb-b18dfaa1a002", "user-role-v1", "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "29a69b83-dfa9-47a6-a7cb-b18dfaa1a001");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "29a69b83-dfa9-47a6-a7cb-b18dfaa1a002");

            migrationBuilder.InsertData(
                table: "Beers",
                columns: new[] { "Id", "AlcoholContent", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 5.0, "A light and refreshing ale with a balanced hop flavor.", "Pale Ale" },
                    { 2, 6.5, "A dark and rich beer with roasted malt flavors.", "Stout" },
                    { 3, 7.0, "An India Pale Ale with a strong hop aroma and bitterness.", "IPA" },
                    { 4, 4.5, "A crisp and clean beer with a smooth finish.", "Lager" },
                    { 5, 4.7999999999999998, "A light and fruity beer made with wheat malt.", "Wheat Beer" },
                    { 6, 4.9000000000000004, "A pale lager with a light body and a slightly bitter taste.", "Pilsner" },
                    { 7, 5.5, "A dark beer with a rich and malty flavor.", "Porter" },
                    { 8, 6.0, "A farmhouse ale with a fruity and spicy character.", "Saison" },
                    { 9, 5.2000000000000002, "A medium-bodied ale with a balanced malt and hop profile.", "Amber Ale" },
                    { 10, 4.7000000000000002, "A light and easy-drinking ale with a mild hop flavor.", "Blonde Ale" }
                });
        }
    }
}
