using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
 
#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DatingSite.Migrations
{
    /// <inheritdoc />
    public partial class SeedInterestsLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "InterestUserProfile",
                columns: new[] { "InterestsId", "UsersId" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 1, 5 },
                    { 2, 2 },
                    { 2, 3 },
                    { 2, 6 },
                    { 3, 1 },
                    { 3, 5 },
                    { 3, 6 },
                    { 4, 1 },
                    { 4, 4 },
                    { 5, 2 },
                    { 5, 3 },
                    { 5, 5 },
                    { 6, 1 },
                    { 6, 4 },
                    { 6, 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 3, 5 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 3, 6 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 5, 2 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 5, 3 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 6, 1 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 6, 4 });

            migrationBuilder.DeleteData(
                table: "InterestUserProfile",
                keyColumns: new[] { "InterestsId", "UsersId" },
                keyValues: new object[] { 6, 6 });
        }
    }
}
