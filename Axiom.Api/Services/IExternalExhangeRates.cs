namespace Axiom.Api.Services;

public interface IExternalExhangeRates
{
    Task<ExternalExchangeRateResponse> PublicExhangeRate(
        long companyId,
        string currencyCode,
        CancellationToken cancellationToken = default);
}