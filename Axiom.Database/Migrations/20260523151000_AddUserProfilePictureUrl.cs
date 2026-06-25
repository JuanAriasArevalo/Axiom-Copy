using Axiom.Database.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Axiom.Database.Migrations
{
    [DbContext(typeof(AxiomDbContext))]
    [Migration("20260523151000_AddUserProfilePictureUrl")]
    public partial class AddUserProfilePictureUrl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[Users]', N'U') IS NOT NULL
                    AND COL_LENGTH(N'Users', N'ProfilePictureUrl') IS NULL
                BEGIN
                    ALTER TABLE [Users] ADD [ProfilePictureUrl] nvarchar(2048) NULL;
                END
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[Users]', N'U') IS NOT NULL
                    AND COL_LENGTH(N'Users', N'ProfilePictureUrl') IS NOT NULL
                BEGIN
                    ALTER TABLE [Users] DROP COLUMN [ProfilePictureUrl];
                END
                """);
        }
    }
}
