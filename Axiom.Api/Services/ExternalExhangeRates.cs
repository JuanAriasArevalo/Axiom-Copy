using System.Text.Json.Serialization;
using Axiom.Repository.Interfaces;

namespace Axiom.Api.Services;

public class ExternalExhangeRates(
    HttpClient httpClient,
    IConfiguration configuration,
    IExchangeRateRepository exchangeRateRepository)
    : IExternalExhangeRates
{
    private const string DefaultApiKey = "4bd508a76b60398504fd389f";

    private readonly string _apiKey = string.IsNullOrWhiteSpace(configuration["ExchangeRateApi:ApiKey"])
        ? DefaultApiKey
        : configuration["ExchangeRateApi:ApiKey"]!;

    public async Task<ExternalExchangeRateResponse> PublicExhangeRate(long companyId, string currencyCode,
        CancellationToken cancellationToken = default)
    {
        var sourceCurrencyCode = NormalizeCurrencyCode(currencyCode);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var requestUri = $"v6/{_apiKey}/history/{sourceCurrencyCode}/{today.Year}/{today.Month}/{today.Day}";

        var response = await httpClient.GetFromJsonAsync<ExternalExchangeRateResponse>(
                           requestUri,
                           cancellationToken)
                       ?? throw new InvalidOperationException("Exchange rate API returned an empty response.");

        if (!string.Equals(response.Result, "success", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                $"Exchange rate API returned '{response.Result}' for '{sourceCurrencyCode}'.");

        await exchangeRateRepository.UpsertRatesAsync(companyId, sourceCurrencyCode, today, response.ConversionRates,
            cancellationToken);

        return response;
    }

    private static string NormalizeCurrencyCode(string currencyCode)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.", nameof(currencyCode));

        var normalizedCurrencyCode = currencyCode.Trim().ToUpperInvariant();
        if (normalizedCurrencyCode.Length != 3)
            throw new ArgumentException("Currency code must be 3 characters.", nameof(currencyCode));

        return normalizedCurrencyCode;
    }
}

public class ExternalExchangeRateResponse
{
    [JsonPropertyName("result")] public string Result { get; set; } = string.Empty;

    [JsonPropertyName("documentation")] public string Documentation { get; set; } = string.Empty;

    [JsonPropertyName("terms_of_use")] public string TermsOfUse { get; set; } = string.Empty;

    [JsonPropertyName("year")] public int Year { get; set; }

    [JsonPropertyName("month")] public int Month { get; set; }

    [JsonPropertyName("day")] public int Day { get; set; }

    [JsonPropertyName("base_code")] public string BaseCode { get; set; } = string.Empty;

    [JsonPropertyName("conversion_rates")]
    public Dictionary<string, decimal> ConversionRates { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}