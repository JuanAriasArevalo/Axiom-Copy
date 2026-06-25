using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Axiom.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddingCompanyIdToExchangeRateTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CompanyId",
                table: "ExchangeRates",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_CompanyId",
                table: "ExchangeRates",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExchangeRates_Companies_CompanyId",
                table: "ExchangeRates",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExchangeRates_Companies_CompanyId",
                table: "ExchangeRates");

            migrationBuilder.DropIndex(
                name: "IX_ExchangeRates_CompanyId",
                table: "ExchangeRates");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ExchangeRates");
        }
    }
}
