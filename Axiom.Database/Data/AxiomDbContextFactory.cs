using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Axiom.Database.Data;

public sealed class AxiomDbContextFactory : IDesignTimeDbContextFactory<AxiomDbContext>
{
    public AxiomDbContext CreateDbContext(string[] args)
    {
        var connectionString = ResolveConnectionString(args)
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found. Provide it in appsettings.json, " +
                "ConnectionStrings__DefaultConnection, AXIOM_DEFAULT_CONNECTION, or --connection <value>.");

        var optionsBuilder = new DbContextOptionsBuilder<AxiomDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new AxiomDbContext(optionsBuilder.Options);
    }

    private static string? ResolveConnectionString(string[] args)
    {
        var fromArgs = GetConnectionStringFromArgs(args);
        if (!string.IsNullOrWhiteSpace(fromArgs))
        {
            return fromArgs;
        }

        var fromEnvironment = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? Environment.GetEnvironmentVariable("AXIOM_DEFAULT_CONNECTION");
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            return fromEnvironment;
        }

        foreach (var path in GetCandidateSettingsPaths())
        {
            var fromFile = TryGetConnectionString(path);
            if (!string.IsNullOrWhiteSpace(fromFile))
            {
                return fromFile;
            }
        }

        return null;
    }

    private static string? GetConnectionStringFromArgs(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            if (string.Equals(args[i], "--connection", StringComparison.OrdinalIgnoreCase)
                && i + 1 < args.Length)
            {
                return args[i + 1];
            }
        }

        return null;
    }

    private static IEnumerable<string> GetCandidateSettingsPaths()
    {
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (current is not null)
        {
            foreach (var relativePath in GetRelativeSettingsPaths())
            {
                yield return Path.Combine(current.FullName, relativePath);
            }

            current = current.Parent;
        }
    }

    private static IEnumerable<string> GetRelativeSettingsPaths()
    {
        yield return Path.Combine("Axiom.Api", "appsettings.Development.json");
        yield return Path.Combine("Axiom.Api", "appsettings.json");
        yield return Path.Combine("Axiom.Identity", "appsettings.Development.json");
        yield return Path.Combine("Axiom.Identity", "appsettings.json");
        yield return "appsettings.Development.json";
        yield return "appsettings.json";
    }

    private static string? TryGetConnectionString(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        if (!document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings)
            || !connectionStrings.TryGetProperty("DefaultConnection", out var defaultConnection)
            || defaultConnection.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return defaultConnection.GetString();
    }
}
