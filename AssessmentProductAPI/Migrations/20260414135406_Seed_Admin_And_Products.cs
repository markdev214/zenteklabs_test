using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AssessmentProductAPI.Migrations
{
    /// <inheritdoc />
    public partial class Seed_Admin_And_Products : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AppUsers",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), "123456", "admin" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Colour", "Name", "Price" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), "Red", "Red T-Shirt", 1200m },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "Blue", "Blue Jeans", 2500m },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "Black", "Black Shoes", 4500m },
                    { new Guid("20000000-0000-0000-0000-000000000004"), "White", "White Cap", 800m },
                    { new Guid("20000000-0000-0000-0000-000000000005"), "Green", "Green Jacket", 5200m },
                    { new Guid("20000000-0000-0000-0000-000000000006"), "Yellow", "Yellow Socks", 300m },
                    { new Guid("20000000-0000-0000-0000-000000000007"), "Grey", "Grey Hoodie", 2800m },
                    { new Guid("20000000-0000-0000-0000-000000000008"), "Brown", "Brown Belt", 950m },
                    { new Guid("20000000-0000-0000-0000-000000000009"), "Purple", "Purple Scarf", 1100m },
                    { new Guid("20000000-0000-0000-0000-000000000010"), "Orange", "Orange Bag", 3400m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000010"));
        }
    }
}
