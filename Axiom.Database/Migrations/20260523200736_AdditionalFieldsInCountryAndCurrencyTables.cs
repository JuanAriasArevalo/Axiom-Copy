using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Axiom.Database.Migrations
{
    /// <inheritdoc />
    public partial class AdditionalFieldsInCountryAndCurrencyTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Countries_Code",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Countries");

            migrationBuilder.AlterColumn<string>(
                name: "Symbol",
                table: "Currencies",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<string>(
                name: "Code2",
                table: "Countries",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Code3",
                table: "Countries",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OfficialName",
                table: "Countries",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_Code2",
                table: "Countries",
                column: "Code2",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Countries_Code3",
                table: "Countries",
                column: "Code3",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Countries_Code2",
                table: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_Countries_Code3",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Code2",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Code3",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "OfficialName",
                table: "Countries");

            migrationBuilder.AlterColumn<string>(
                name: "Symbol",
                table: "Currencies",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Countries",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_Code",
                table: "Countries",
                column: "Code",
                unique: true);
        }
    }
}
