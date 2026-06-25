using System.Windows;
using Serilog;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Net.Http;
using Axiom.Shared.Logging;
using Axiom.DataServices;
using Axiom.App.Services;

namespace Axiom.App;

public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;
    public IConfiguration Configuration { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        Configuration = builder.Build();

        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);

        ServiceProvider = serviceCollection.BuildServiceProvider();

        var authService = ServiceProvider.GetRequiredService<AuthService>();
        var loginSuccess = await authService.LoginAsync();

        if (!loginSuccess)
        {
            MessageBox.Show("Login failed. Closing application.");
            Shutdown();
            return;
        }

        var httpClientFactory = ServiceProvider.GetRequiredService<IHttpClientFactory>();
        var httpClient = httpClientFactory.CreateClient("Axiom.Api");

        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Sink(new ApiSink(httpClient, "App"))
            .WriteTo.File(@"C:\logs\Axiom\log-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        Log.Information("App started and user logged in");

        var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(Configuration);
        services.AddSingleton<AuthService>();
        services.AddTransient<TokenHandler>();

        // Configure HttpClient
        services.AddHttpClient("Axiom.Api", client =>
        {
            client.BaseAddress = new Uri(Configuration["ApiBaseUrl"] ?? "https://localhost:7012/");
        }).AddHttpMessageHandler<TokenHandler>();

        services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Axiom.Api"));
        RegisterDataServices(services);

        // Register Windows
        services.AddTransient<MainWindow>();
    }

    private static void RegisterDataServices(IServiceCollection services)
    {
        services.AddAxiomDataServices();
    }
}

