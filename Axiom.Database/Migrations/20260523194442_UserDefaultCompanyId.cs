using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Axiom.Database.Migrations
{
    /// <inheritdoc />
    public partial class UserDefaultCompanyId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "DefaultCompanyId",
                table: "Users",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: -1L,
                columns: new[] { "DefaultCompanyId", "Email", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { 0L, "SysAdmin@Axiom", "SYSADMIN@AXIOM", "SYSADMIN@AXIOM", "SysAdmin@Axiom" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultCompanyId",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: -1L,
                columns: new[] { "Email", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "SysAdmin@Smb", "SYSADMIN@SMB", "SYSADMIN@SMB", "SysAdmin@Smb" });
        }
    }
}
