using System.Threading.RateLimiting;
using Axiom.Api.Authorization;
using Axiom.Api.Mappings;
using Axiom.Api.Middleware;
using Axiom.Api.Services;
using Axiom.Database.Auditing;
using Axiom.Database.Data;
using Axiom.Repository.Interfaces;
using Axiom.Repository.Repositories;
using Axiom.Shared.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Sinks.MSSqlServer;

namespace Axiom.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configure Serilog
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                               ?? throw new InvalidOperationException(
                                   "Connection string 'DefaultConnection' is not configured.");
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Logger(databaseLogger => databaseLogger
                .Filter.ByExcluding(SerilogConfigurator.IsLoggingEndpointFrameworkEvent)
                .WriteTo.MSSqlServer(
                    connectionString: connectionString,
                    new MSSqlServerSinkOptions
                        { TableName = "Logs", AutoCreateSqlTable = false },
                    columnOptions: SerilogConfigurator.GetColumnOptions()))
            .WriteTo.File(@"C:\logs\axiom\log-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        builder.Host.UseSerilog();

        // Add services to the container.
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options =>
            {
                options.Authority = GetRequiredHttpsUri(builder.Configuration, "Authentication:Authority");
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Authentication:Audience"] ?? "axiom_api"
                };
            });

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicyNames.SysAdmin, policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.AddRequirements(new SysAdminRequirement());
            });
        });
        builder.Services.AddScoped<IAuthorizationHandler, SysAdminAuthorizationHandler>();
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("LogsPolicy", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.User.Identity?.Name
                                  ?? httpContext.Connection.RemoteIpAddress?.ToString()
                                  ?? "anonymous",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 60,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
        });

        builder.Services.AddDbContext<AxiomDbContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddScoped<IAuditUserProvider, HttpContextAuditUserProvider>();
        builder.Services.AddScoped<ICompanyAccessService, CompanyAccessService>();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("BlazorCors", policy =>
            {
                policy.WithOrigins(GetRequiredHttpsOrigin(builder.Configuration, "Cors:BlazorOrigin"))
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>(), typeof(MappingProfile));
        builder.Services.AddHttpClient<IExternalExhangeRates, ExternalExhangeRates>(client =>
        {
            client.BaseAddress = new Uri("https://v6.exchangerate-api.com/");
        });

        RegisterRepositories(builder.Services);

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        else
        {
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsync("An unexpected error occurred.");
                });
            });
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseCors("BlazorCors");

        app.UseMiddleware<SerilogEnrichmentMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();

        app.MapControllers();

        app.Run();
    }

    private static void RegisterRepositories(IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        var repositoryInterfaceType = typeof(IRepository<>);
        var registrations = typeof(Repository<>).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false })
            .SelectMany(implementationType => implementationType.GetInterfaces()
                .Where(IsRepositoryInterface)
                .Select(serviceType => new { serviceType, implementationType }));

        foreach (var registration in registrations)
        {
            services.AddScoped(registration.serviceType, registration.implementationType);
        }

        bool IsRepositoryInterface(Type interfaceType)
        {
            return interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == repositoryInterfaceType
                   || interfaceType.GetInterfaces().Any(inheritedInterface =>
                       inheritedInterface.IsGenericType
                       && inheritedInterface.GetGenericTypeDefinition() == repositoryInterfaceType);
        }
    }

    private static string GetRequiredHttpsUri(IConfiguration configuration, string key)
    {
        var value = configuration[key]
                    ?? throw new InvalidOperationException($"Configuration value '{key}' is not configured.");

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException($"Configuration value '{key}' must be an absolute HTTPS URI.");
        }

        return uri.AbsoluteUri.TrimEnd('/');
    }

    private static string GetRequiredHttpsOrigin(IConfiguration configuration, string key)
    {
        var value = GetRequiredHttpsUri(configuration, key);
        var uri = new Uri(value);
        if (value.Contains('*', StringComparison.Ordinal)
            || (!string.IsNullOrEmpty(uri.AbsolutePath) && uri.AbsolutePath != "/"))
        {
            throw new InvalidOperationException($"Configuration value '{key}' must be an exact HTTPS origin.");
        }

        return uri.GetLeftPart(UriPartial.Authority);
    }
}