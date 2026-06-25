using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Axiom.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddingUniqueIndexToExchangeRate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExchangeRates_CompanyId",
                table: "ExchangeRates");

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_CompanyId_SourceCurrencyId_TargetCurrencyId_Date",
                table: "ExchangeRates",
                columns: new[] { "CompanyId", "SourceCurrencyId", "TargetCurrencyId", "Date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExchangeRates_CompanyId_SourceCurrencyId_TargetCurrencyId_Date",
                table: "ExchangeRates");

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_CompanyId",
                table: "ExchangeRates",
                column: "CompanyId");
        }
    }
}
