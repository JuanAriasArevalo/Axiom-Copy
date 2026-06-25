using Axiom.Database.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Axiom.Database.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(AxiomDbContext))]
    [Migration("20260523203000_AddCompanyRoleAccessModel")]
    public partial class AddCompanyRoleAccessModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[UserCompanyRoles]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [UserCompanyRoles] (
                        [Id] bigint NOT NULL IDENTITY,
                        [UserId] bigint NOT NULL,
                        [CompanyId] bigint NOT NULL,
                        [RoleName] nvarchar(256) NOT NULL,
                        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_UserCompanyRoles_CreatedAt] DEFAULT (SYSUTCDATETIME()),
                        [CreatedById] bigint NOT NULL CONSTRAINT [DF_UserCompanyRoles_CreatedById] DEFAULT (CONVERT(bigint, -1)),
                        [ModifiedAt] datetime2 NULL,
                        [ModifiedById] bigint NULL,
                        CONSTRAINT [PK_UserCompanyRoles] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_UserCompanyRoles_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_UserCompanyRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
                    );
                END

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_UserCompanyRoles_UserId_CompanyId_RoleName' AND [object_id] = OBJECT_ID(N'[UserCompanyRoles]'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_UserCompanyRoles_UserId_CompanyId_RoleName] ON [UserCompanyRoles] ([UserId], [CompanyId], [RoleName]);
                END

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_UserCompanyRoles_CompanyId_RoleName' AND [object_id] = OBJECT_ID(N'[UserCompanyRoles]'))
                BEGIN
                    CREATE INDEX [IX_UserCompanyRoles_CompanyId_RoleName] ON [UserCompanyRoles] ([CompanyId], [RoleName]);
                END

                IF OBJECT_ID(N'[Currencies]', N'U') IS NOT NULL
                    AND NOT EXISTS (SELECT 1 FROM [Currencies] WHERE [Id] = 1)
                BEGIN
                    SET IDENTITY_INSERT [Currencies] ON;
                    INSERT INTO [Currencies] ([Id], [Code], [Name], [Symbol], [DecimalPlaces], [CreatedAt], [CreatedById])
                    VALUES (1, N'USD', N'US Dollar', N'$', 2, SYSUTCDATETIME(), -1);
                    SET IDENTITY_INSERT [Currencies] OFF;
                END

                IF OBJECT_ID(N'[Countries]', N'U') IS NOT NULL
                    AND NOT EXISTS (SELECT 1 FROM [Countries] WHERE [Id] = 1)
                BEGIN
                    SET IDENTITY_INSERT [Countries] ON;
                    INSERT INTO [Countries] ([Id], [Code2], [Code3], [Name], [OfficialName], [DefaultCurrencyId], [CreatedAt], [CreatedById])
                    VALUES (1, N'US', N'USA', N'United States', N'United States of America', 1, SYSUTCDATETIME(), -1);
                    SET IDENTITY_INSERT [Countries] OFF;
                END

                IF OBJECT_ID(N'[Companies]', N'U') IS NOT NULL
                    AND EXISTS (SELECT 1 FROM [Companies] WHERE [Id] = 1)
                BEGIN
                    UPDATE [Companies]
                    SET [Name] = N'Demo Inc.',
                        [BaseCurrencyId] = 1
                    WHERE [Id] = 1;
                END
                ELSE IF OBJECT_ID(N'[Companies]', N'U') IS NOT NULL
                BEGIN
                    SET IDENTITY_INSERT [Companies] ON;
                    INSERT INTO [Companies] ([Id], [Code], [Name], [CountryId], [BaseCurrencyId], [CreatedAt], [CreatedById])
                    VALUES (1, N'DEMO', N'Demo Inc.', 1, 1, SYSUTCDATETIME(), -1);
                    SET IDENTITY_INSERT [Companies] OFF;
                END

                IF OBJECT_ID(N'[Roles]', N'U') IS NOT NULL
                    AND NOT EXISTS (SELECT 1 FROM [Roles] WHERE [NormalizedName] = N'GUEST')
                BEGIN
                    INSERT INTO [Roles] ([Name], [NormalizedName], [ConcurrencyStamp], [CreatedAt], [CreatedById])
                    VALUES (N'Guest', N'GUEST', CONVERT(nvarchar(36), NEWID()), SYSUTCDATETIME(), -1);
                END

                IF OBJECT_ID(N'[Roles]', N'U') IS NOT NULL
                    AND NOT EXISTS (SELECT 1 FROM [Roles] WHERE [NormalizedName] = N'SYSADMIN')
                BEGIN
                    INSERT INTO [Roles] ([Name], [NormalizedName], [ConcurrencyStamp], [CreatedAt], [CreatedById])
                    VALUES (N'SysAdmin', N'SYSADMIN', CONVERT(nvarchar(36), NEWID()), SYSUTCDATETIME(), -1);
                END

                IF OBJECT_ID(N'[Users]', N'U') IS NOT NULL
                BEGIN
                    UPDATE [Users]
                    SET [DefaultCompanyId] = 1
                    WHERE [Id] = -1;
                END

                IF OBJECT_ID(N'[Users]', N'U') IS NOT NULL
                    AND OBJECT_ID(N'[Roles]', N'U') IS NOT NULL
                    AND OBJECT_ID(N'[UserRoles]', N'U') IS NOT NULL
                    AND EXISTS (SELECT 1 FROM [Users] WHERE [Id] = -1)
                    AND EXISTS (SELECT 1 FROM [Roles] WHERE [NormalizedName] = N'SYSADMIN')
                    AND NOT EXISTS (
                        SELECT 1
                        FROM [UserRoles]
                        INNER JOIN [Roles] ON [Roles].[Id] = [UserRoles].[RoleId]
                        WHERE [UserRoles].[UserId] = -1
                            AND [Roles].[NormalizedName] = N'SYSADMIN'
                    )
                BEGIN
                    INSERT INTO [UserRoles] ([UserId], [RoleId])
                    SELECT -1, [Id]
                    FROM [Roles]
                    WHERE [NormalizedName] = N'SYSADMIN';
                END

                IF OBJECT_ID(N'[Users]', N'U') IS NOT NULL
                    AND OBJECT_ID(N'[Roles]', N'U') IS NOT NULL
                    AND OBJECT_ID(N'[UserRoles]', N'U') IS NOT NULL
                    AND OBJECT_ID(N'[UserCompanyRoles]', N'U') IS NOT NULL
                BEGIN
                    UPDATE [Users]
                    SET [DefaultCompanyId] = 1
                    WHERE [Id] IN (
                        SELECT [UserRoles].[UserId]
                        FROM [UserRoles]
                        INNER JOIN [Roles] ON [Roles].[Id] = [UserRoles].[RoleId]
                        WHERE [Roles].[NormalizedName] = N'GUEST'
                    )
                    AND [DefaultCompanyId] = 0;

                    INSERT INTO [UserCompanyRoles] ([UserId], [CompanyId], [RoleName], [CreatedAt], [CreatedById])
                    SELECT [UserRoles].[UserId], 1, N'Guest', SYSUTCDATETIME(), -1
                    FROM [UserRoles]
                    INNER JOIN [Roles] ON [Roles].[Id] = [UserRoles].[RoleId]
                    WHERE [Roles].[NormalizedName] = N'GUEST'
                        AND NOT EXISTS (
                            SELECT 1
                            FROM [UserCompanyRoles]
                            WHERE [UserCompanyRoles].[UserId] = [UserRoles].[UserId]
                                AND [UserCompanyRoles].[CompanyId] = 1
                                AND [UserCompanyRoles].[RoleName] = N'Guest'
                        );
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[UserCompanyRoles]', N'U') IS NOT NULL
                BEGIN
                    DROP TABLE [UserCompanyRoles];
                END

                IF OBJECT_ID(N'[Users]', N'U') IS NOT NULL
                BEGIN
                    UPDATE [Users]
                    SET [DefaultCompanyId] = 0
                    WHERE [Id] = -1
                        AND [DefaultCompanyId] = 1;
                END
                """);
        }
    }
}
