using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DatingSite.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Profiles",
                columns: new[] { "Id", "Age", "Bio", "City", "Name" },
                values: new object[,]
                {
                    { 4, 23, "Играю на гитаре, изучаю фронтенд и обожаю авторское кино.", "Санкт-Петербург", "София" },
                    { 5, 27, "Обожаю походы с палатками, настольные игры и научную фантастику.", "Екатеринбург", "Дмитрий" },
                    { 6, 25, "Хожу в тренажерный зал, по вечерам смотрю триллеры и читаю биографии.", "Екатеринбург", "Артем" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Profiles",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
