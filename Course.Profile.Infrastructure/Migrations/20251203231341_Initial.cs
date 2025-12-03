using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Course.Profile.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "xL0u2WQXA90ctzXMtta/rhOMHxkJ6Tv7U1hCTB0MjmGJt8a4+2kHrMG8CxEVkEm5");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "bfvCDfTIzVG7o6zCTgGbNeZeKPONjF5Ndj0YEUcQ9YJG34ODOgeXG8zXsh7TTDcd");
        }
    }
}
