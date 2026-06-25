using System.Net.Http.Json;
using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class ExchangeRateDataService : DataService<ExchangeRateDto>, IExchangeRateDataService
{
    public ExchangeRateDataService(HttpClient httpClient) : base(httpClient, "api/exchangerates")
    {
    }

    public async Task<decimal> GetExchangeRateAsync(long companyId, string sourceCurrencyCode,
        string targetCurrencyCode)
    {
        var sourceCode = Uri.EscapeDataString(sourceCurrencyCode);
        var targetCode = Uri.EscapeDataString(targetCurrencyCode);

        return await _httpClient.GetFromJsonAsync<decimal>($"{_controllerName}/{companyId}/{sourceCode}/{targetCode}");
    }
}