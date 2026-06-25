using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Axiom.Database.Migrations
{
    /// <inheritdoc />
    public partial class CurrencyEntityChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Currencies_Code",
                table: "Currencies");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Currencies");

            migrationBuilder.AddColumn<string>(
                name: "Code2",
                table: "Currencies",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Code3",
                table: "Currencies",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_Code2",
                table: "Currencies",
                column: "Code2",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_Code3",
                table: "Currencies",
                column: "Code3",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Currencies_Code2",
                table: "Currencies");

            migrationBuilder.DropIndex(
                name: "IX_Currencies_Code3",
                table: "Currencies");

            migrationBuilder.DropColumn(
                name: "Code2",
                table: "Currencies");

            migrationBuilder.DropColumn(
                name: "Code3",
                table: "Currencies");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Currencies",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_Code",
                table: "Currencies",
                column: "Code",
                unique: true);
        }
    }
}
