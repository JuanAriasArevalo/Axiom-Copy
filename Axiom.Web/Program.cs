using Axiom.Shared.Logging;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Serilog;
using Axiom.DataServices;
using Axiom.DataServices.Interfaces;
using Axiom.DataServices.Services;
using Axiom.Web.Services;
using Radzen;

namespace Axiom.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
        var apiScopes = GetScopes(builder.Configuration).ToArray();

        builder.Services.AddRadzenComponents();
        
        builder.Services.AddHttpClient("Axiom.Api", client => client.BaseAddress = new Uri(apiBaseUrl))
            .AddHttpMessageHandler(sp => CreateApiAuthorizationHandler(sp, apiBaseUrl, apiScopes));

        builder.Services.AddHttpClient("Axiom.Api.Logs", client => client.BaseAddress = new Uri(apiBaseUrl))
            .AddHttpMessageHandler(sp => CreateApiAuthorizationHandler(sp, apiBaseUrl, apiScopes))
            .RemoveAllLoggers();

        builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Axiom.Api"));

        RegisterDataServices(builder.Services);
        
        builder.Services.AddScoped<Cache>();

        builder.Services.AddOidcAuthentication(options =>
        {
            options.ProviderOptions.Authority = GetRequiredHttpsUri(builder.Configuration, "Identity:Authority");
            options.ProviderOptions.ClientId = GetRequiredValue(builder.Configuration, "Identity:ClientId");
            options.ProviderOptions.ResponseType = "code";
            foreach (var scope in apiScopes)
            {
                options.ProviderOptions.DefaultScopes.Add(scope);
            }
        });

        HttpClient? logHttpClient = null;
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.BrowserConsole()
            .WriteTo.Sink(new ApiSink(() => logHttpClient, "Web"))
            .CreateLogger();

        builder.Logging.AddSerilog();

        var host = builder.Build();
        logHttpClient = host.Services.GetRequiredService<IHttpClientFactory>().CreateClient("Axiom.Api.Logs");

        await host.RunAsync();
    }

    private static void RegisterDataServices(IServiceCollection services)
    {
        services.AddAxiomDataServices();
        services.AddScoped<ILogsDataService>(sp =>
            new LogsDataService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("Axiom.Api.Logs")));
    }

    private static string GetRequiredValue(IConfiguration configuration, string key)
    {
        return configuration[key]
            ?? throw new InvalidOperationException($"Configuration value '{key}' is not configured.");
    }

    private static string GetRequiredHttpsUri(IConfiguration configuration, string key)
    {
        var value = GetRequiredValue(configuration, key);
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException($"Configuration value '{key}' must be an absolute HTTPS URI.");
        }

        return uri.AbsoluteUri.TrimEnd('/');
    }

    private static IEnumerable<string> GetScopes(IConfiguration configuration)
    {
        var scopes = configuration.GetSection("Identity:Scopes").Get<string[]>()
            ?? ["axiom_api.full_access"];

        return scopes.Where(scope => !string.IsNullOrWhiteSpace(scope));
    }

    private static AuthorizationMessageHandler CreateApiAuthorizationHandler(
        IServiceProvider serviceProvider,
        string apiBaseUrl,
        string[] scopes)
    {
        return serviceProvider.GetRequiredService<AuthorizationMessageHandler>()
            .ConfigureHandler(
                authorizedUrls: [apiBaseUrl],
                scopes: scopes);
    }
}
