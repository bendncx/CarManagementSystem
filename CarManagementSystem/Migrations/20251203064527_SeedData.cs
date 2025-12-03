using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(93), new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(103), "Black", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(105), new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(105), "Blue", "System" }
                });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(259), new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(260), "Bmw", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(261), new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(262), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(312), new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(313), "i4", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(314), new DateTime(2025, 12, 3, 14, 45, 27, 147, DateTimeKind.Local).AddTicks(315), "X5", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
