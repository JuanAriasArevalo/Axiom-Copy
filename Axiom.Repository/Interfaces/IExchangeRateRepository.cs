using Axiom.Database.Entities;

namespace Axiom.Repository.Interfaces;

public interface IExchangeRateRepository : IRepository<ExchangeRate>
{
    Task<ExchangeRate?> GetByCurrencyCodesAndDateAsync(
        long companyId,
        string sourceCurrencyCode,
        string targetCurrencyCode,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<decimal?> GetRateAsync(
        long companyId,
        string sourceCurrencyCode,
        string targetCurrencyCode,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task UpsertRatesAsync(
        long companyId,
        string sourceCurrencyCode,
        DateOnly date,
        IReadOnlyDictionary<string, decimal> conversionRates,
        CancellationToken cancellationToken = default);
}