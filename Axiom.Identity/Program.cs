using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Axiom.Database.Auditing;
using Axiom.Database.Data;
using Axiom.Database.Entities;
using System.Security.Cryptography.X509Certificates;
using Axiom.Identity.Services;
using Axiom.Repository.Interfaces;
using Axiom.Repository.Repositories;
using Axiom.Shared.Authorization;
using Axiom.Shared.Logging;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Radzen;

namespace Axiom.Identity;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configure Serilog
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.MSSqlServer(
                connectionString: connectionString,
                sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions { TableName = "Logs", AutoCreateSqlTable = false },
                columnOptions: SerilogConfigurator.GetColumnOptions())
            .CreateLogger();

        builder.Host.UseSerilog();
        builder.Services.AddRadzenComponents();
        builder.Services.AddCascadingAuthenticationState();

        // Add services to the container.
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddDbContext<AxiomDbContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddScoped<IAuditUserProvider, HttpContextAuditUserProvider>();
        RegisterIdentityRepositories(builder.Services);

        builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.SignIn.RequireConfirmedEmail = true;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<AxiomDbContext>()
            .AddDefaultTokenProviders();

        var identityServerBuilder = builder.Services.AddIdentityServer(options =>
            {
                options.Events.RaiseErrorEvents = true;
                options.Events.RaiseInformationEvents = true;
                options.Events.RaiseFailureEvents = true;
                options.Events.RaiseSuccessEvents = true;

                options.UserInteraction.LoginUrl = "/Account/Login";
                options.UserInteraction.LogoutUrl = "/Account/Logout";
            })
            .AddInMemoryIdentityResources(Config.IdentityResources)
            .AddInMemoryApiScopes(Config.ApiScopes)
            .AddInMemoryApiResources(Config.ApiResources)
            .AddInMemoryClients(Config.GetClients(builder.Configuration))
            .AddAspNetIdentity<ApplicationUser>();

        if (builder.Environment.IsDevelopment())
        {
            identityServerBuilder.AddDeveloperSigningCredential();
        }
        else
        {
            identityServerBuilder.AddSigningCredential(LoadSigningCertificate(builder.Configuration));
        }

        builder.Services.AddAuthentication()
            .AddGoogle(options =>
            {
                options.ClientId = GetRequiredConfigurationValue(builder.Configuration, "Authentication:Google:ClientId");
                options.ClientSecret = GetRequiredConfigurationValue(builder.Configuration, "Authentication:Google:ClientSecret");
                options.ClaimActions.MapJsonKey("picture", "picture");
            })
            .AddMicrosoftAccount(options =>
            {
                options.ClientId = builder.Configuration["Authentication:Microsoft:ClientId"] ?? "placeholder";
                options.ClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"] ?? "placeholder";
                options.ClaimActions.MapJsonKey("picture", "picture");
            });

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseIdentityServer();
        app.UseAuthorization();
        app.UseAntiforgery();

        // Middleware for Serilog enrichment
        app.Use(async (context, next) =>
        {
            var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var user = context.User?.Identity?.Name ?? "anonymous";
            using (Serilog.Context.LogContext.PushProperty("OriginIP", ip))
            using (Serilog.Context.LogContext.PushProperty("LoggedUser", user))
            using (Serilog.Context.LogContext.PushProperty("Client", "Identity"))
            {
                await next();
            }
        });

        EnsureDatabaseAndRequiredRoles(app).GetAwaiter().GetResult();

        app.MapPost("/Account/PerformExternalLogin", PerformExternalLogin);

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }

    private static void RegisterIdentityRepositories(IServiceCollection services)
    {
        services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();
        services.AddScoped<IApplicationRoleRepository, ApplicationRoleRepository>();
        services.AddScoped<IUserCompanyRoleRepository, UserCompanyRoleRepository>();
        services.AddScoped<IRepository<ApplicationUser>, ApplicationUserRepository>();
        services.AddScoped<IRepository<ApplicationRole>, ApplicationRoleRepository>();
        services.AddScoped<IRepository<UserCompanyRole>, UserCompanyRoleRepository>();
    }

    private static X509Certificate2 LoadSigningCertificate(IConfiguration configuration)
    {
        var certificatePath = configuration["IdentityServer:SigningCertificate:Path"];
        if (string.IsNullOrWhiteSpace(certificatePath))
        {
            throw new InvalidOperationException("IdentityServer signing certificate path is not configured.");
        }

        if (!Path.IsPathRooted(certificatePath))
        {
            certificatePath = Path.Combine(AppContext.BaseDirectory, certificatePath);
        }

        if (!File.Exists(certificatePath))
        {
            throw new InvalidOperationException($"IdentityServer signing certificate was not found at '{certificatePath}'.");
        }

        var password = configuration["IdentityServer:SigningCertificate:Password"];
        return X509CertificateLoader.LoadPkcs12FromFile(
            certificatePath,
            password,
            X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.EphemeralKeySet);
    }

    private static async Task EnsureDatabaseAndRequiredRoles(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AxiomDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await dbContext.Database.MigrateAsync();
        await EnsureRequiredSeedDataAsync(dbContext);
        await EnsureRoleAsync(roleManager, RoleNames.Guest);
        await EnsureRoleAsync(roleManager, RoleNames.SysAdmin);
        await EnsureSystemUserIsSysAdminAsync(userManager);
        await EnsureGuestUsersDemoCompanyAccessAsync(dbContext);
    }

    private static async Task EnsureRoleAsync(RoleManager<ApplicationRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new ApplicationRole(roleName));
        }
    }

    private static async Task EnsureSystemUserIsSysAdminAsync(UserManager<ApplicationUser> userManager)
    {
        var systemUser = await userManager.FindByIdAsync("-1");
        if (systemUser is null || await userManager.IsInRoleAsync(systemUser, RoleNames.SysAdmin))
        {
            return;
        }

        await userManager.AddToRoleAsync(systemUser, RoleNames.SysAdmin);
    }

    private static async Task EnsureGuestUsersDemoCompanyAccessAsync(AxiomDbContext dbContext)
    {
        await dbContext.Database.ExecuteSqlRawAsync($"""
            IF OBJECT_ID(N'[Users]', N'U') IS NOT NULL
                AND OBJECT_ID(N'[Roles]', N'U') IS NOT NULL
                AND OBJECT_ID(N'[UserRoles]', N'U') IS NOT NULL
                AND OBJECT_ID(N'[UserCompanyRoles]', N'U') IS NOT NULL
            BEGIN
                UPDATE [Users]
                SET [DefaultCompanyId] = {AccessDefaults.DemoCompanyId}
                WHERE [Id] IN (
                    SELECT [UserRoles].[UserId]
                    FROM [UserRoles]
                    INNER JOIN [Roles] ON [Roles].[Id] = [UserRoles].[RoleId]
                    WHERE [Roles].[NormalizedName] = N'GUEST'
                )
                AND [DefaultCompanyId] = 0;

                INSERT INTO [UserCompanyRoles] ([UserId], [CompanyId], [RoleName], [CreatedAt], [CreatedById])
                SELECT [UserRoles].[UserId], {AccessDefaults.DemoCompanyId}, N'Guest', SYSUTCDATETIME(), -1
                FROM [UserRoles]
                INNER JOIN [Roles] ON [Roles].[Id] = [UserRoles].[RoleId]
                WHERE [Roles].[NormalizedName] = N'GUEST'
                    AND NOT EXISTS (
                        SELECT 1
                        FROM [UserCompanyRoles]
                        WHERE [UserCompanyRoles].[UserId] = [UserRoles].[UserId]
                            AND [UserCompanyRoles].[CompanyId] = {AccessDefaults.DemoCompanyId}
                            AND [UserCompanyRoles].[RoleName] = N'Guest'
                    );
            END
            """);
    }

    private static Task EnsureRequiredSeedDataAsync(AxiomDbContext dbContext)
    {
        return dbContext.Database.ExecuteSqlRawAsync("""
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

            IF OBJECT_ID(N'[Users]', N'U') IS NOT NULL
            BEGIN
                UPDATE [Users]
                SET [DefaultCompanyId] = 1
                WHERE [Id] = -1;
            END
            """);
    }

    private static async Task<IResult> PerformExternalLogin(
        HttpContext httpContext,
        IAntiforgery antiforgery,
        SignInManager<ApplicationUser> signInManager)
    {
        await antiforgery.ValidateRequestAsync(httpContext);

        var form = await httpContext.Request.ReadFormAsync();
        var provider = form["provider"].ToString();
        var returnUrl = SafeReturnUrl(form["ReturnUrl"].ToString());

        if (string.IsNullOrWhiteSpace(provider))
        {
            return Results.Redirect($"/Account/Login?ReturnUrl={Uri.EscapeDataString(returnUrl)}");
        }

        var redirectUrl = $"/Account/ExternalLogin?Action=Callback&ReturnUrl={Uri.EscapeDataString(returnUrl)}";
        var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        if (string.Equals(provider, GoogleDefaults.AuthenticationScheme, StringComparison.OrdinalIgnoreCase))
        {
            properties.Items[GoogleChallengeProperties.PromptParameterKey] = "select_account";
        }

        return Results.Challenge(properties, new[] { provider });
    }

    private static string GetRequiredConfigurationValue(IConfiguration configuration, string key)
    {
        var value = configuration[key];
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new InvalidOperationException($"Configuration value '{key}' is required.");
    }

    private static string SafeReturnUrl(string? returnUrl)
    {
        if (string.IsNullOrEmpty(returnUrl)) return "/";
        if (returnUrl.StartsWith('/') && !returnUrl.StartsWith("//")) return returnUrl;
        return "/";
    }
}
