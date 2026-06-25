using System.Net.Http.Json;
using Serilog.Core;
using Serilog.Events;

namespace Axiom.Shared.Logging;

public class ApiSink : ILogEventSink
{
    private readonly Func<HttpClient?> _httpClientFactory;
    private readonly string _clientName;

    public ApiSink(HttpClient httpClient, string clientName)
        : this(() => httpClient, clientName)
    {
    }

    public ApiSink(Func<HttpClient?> httpClientFactory, string clientName)
    {
        _httpClientFactory = httpClientFactory;
        _clientName = clientName;
    }

    public void Emit(LogEvent logEvent)
    {
        var httpClient = _httpClientFactory();
        if (httpClient is null)
        {
            return;
        }

        var message = logEvent.RenderMessage();
        var level = logEvent.Level.ToString();
        
        // Use a background task to avoid blocking the UI/main thread
        _ = PostLogAsync(httpClient, new {
            Message = message, 
            Level = level,
            Client = _clientName
        });
    }

    private static async Task PostLogAsync(HttpClient httpClient, object payload)
    {
        try
        {
            await httpClient.PostAsJsonAsync("api/logs", payload);
        }
        catch
        {
            // Logging must not crash the application if telemetry delivery fails.
        }
    }
}
