using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GalleryBusiness.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "ID", "Author", "Category", "CreatedAt", "ISBN", "Quantity", "Title" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quốc Trị", "Công nghệ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "978-604-000-01", 5, "Lập trình C# cơ bản" },
                    { 2, "Robert C. Martin", "Công nghệ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "978-013-235-08", 3, "Clean Code" },
                    { 3, "Paulo Coelho", "Văn học", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "978-604-000-03", 7, "Nhà Giả Kim" },
                    { 4, "Dale Carnegie", "Kỹ năng sống", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "978-604-000-04", 4, "Đắc Nhân Tâm" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "ID", "CreatedAt", "Email", "FullName", "Password", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@fpt.edu.vn", "Admin FPT", "Admin@123", "Admin" },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "student@fpt.edu.vn", "Nguyễn Văn A", "Student@123", "Student" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 2);
        }
    }
}
