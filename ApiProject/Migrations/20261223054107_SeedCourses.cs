using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ApiProject.Migrations
{
    /// <inheritdoc />
    public partial class SeedCourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Fee", "SeatCapacity", "StartingDate", "Title" },
                values: new object[,]
                {
                    { 1, 99.989999999999995, 30, new DateOnly(2026, 4, 1), "C# Fundamentals" },
                    { 2, 149.99000000000001, 25, new DateOnly(2026, 4, 15), "ASP.NET Core Web API" },
                    { 3, 129.99000000000001, 20, new DateOnly(2026, 5, 1), "Entity Framework Core" },
                    { 4, 89.989999999999995, 35, new DateOnly(2026, 5, 15), "SQL Server Basics" },
                    { 5, 159.99000000000001, 25, new DateOnly(2026, 6, 1), "REST API Development" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
