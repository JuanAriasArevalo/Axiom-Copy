using System.Net.Http.Json;
using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class LogsDataService : ILogsDataService
{
    private readonly HttpClient _httpClient;

    public LogsDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task PostLogAsync(LogRequestDto request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/logs", request);
        response.EnsureSuccessStatusCode();
    }
}
