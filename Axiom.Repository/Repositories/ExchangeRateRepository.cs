using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Axiom.Repository.Repositories;

public class ExchangeRateRepository(AxiomDbContext context) : Repository<ExchangeRate>(context), IExchangeRateRepository
{
    public Task<ExchangeRate?> GetByCurrencyCodesAndDateAsync(long companyId, string sourceCurrencyCode,
        string targetCurrencyCode, DateOnly date, CancellationToken cancellationToken = default)
    {
        var sourceCode = NormalizeCurrencyCode(sourceCurrencyCode);
        var targetCode = NormalizeCurrencyCode(targetCurrencyCode);

        return DbSet
            .Include(rate => rate.Company)
            .Include(rate => rate.SourceCurrency)
            .Include(rate => rate.TargetCurrency)
            .FirstOrDefaultAsync(rate =>
                    rate.CompanyId == companyId
                    && rate.Date == date
                    && rate.SourceCurrency.Code3 == sourceCode
                    && rate.TargetCurrency.Code3 == targetCode,
                cancellationToken);
    }

    public Task<decimal?> GetRateAsync(long companyId, string sourceCurrencyCode, string targetCurrencyCode,
        DateOnly date, CancellationToken cancellationToken = default)
    {
        var sourceCode = NormalizeCurrencyCode(sourceCurrencyCode);
        var targetCode = NormalizeCurrencyCode(targetCurrencyCode);

        return DbSet
            .Where(rate =>
                rate.CompanyId == companyId
                && rate.Date == date
                && rate.SourceCurrency.Code3 == sourceCode
                && rate.TargetCurrency.Code3 == targetCode)
            .Select(rate => (decimal?)rate.Rate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpsertRatesAsync(long companyId, string sourceCurrencyCode, DateOnly date,
        IReadOnlyDictionary<string, decimal> conversionRates, CancellationToken cancellationToken = default)
    {
        var sourceCode = NormalizeCurrencyCode(sourceCurrencyCode);
        if (conversionRates.Count == 0) return;

        var companyExists = await Context.Set<Company>()
            .AnyAsync(company => company.Id == companyId, cancellationToken);
        if (!companyExists) throw new InvalidOperationException($"Company '{companyId}' was not found.");

        var currencies = Context.Set<Currency>();
        var sourceCurrency = await currencies
                                 .SingleOrDefaultAsync(currency => currency.Code3 == sourceCode, cancellationToken)
                             ?? throw new InvalidOperationException($"Currency '{sourceCode}' was not found.");

        var targetCodes = conversionRates.Keys
            .Select(NormalizeCurrencyCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var targetCurrencies = await currencies
            .Where(currency => targetCodes.Contains(currency.Code3))
            .ToListAsync(cancellationToken);

        var targetCurrencyByCode = targetCurrencies.ToDictionary(
            currency => currency.Code3,
            StringComparer.OrdinalIgnoreCase);
        var targetCurrencyIds = targetCurrencies.Select(currency => currency.Id).ToArray();

        var existingRates = targetCurrencyIds.Length == 0
            ? []
            : await DbSet
                .Where(rate =>
                    rate.CompanyId == companyId
                    && rate.Date == date
                    && rate.SourceCurrencyId == sourceCurrency.Id
                    && targetCurrencyIds.Contains(rate.TargetCurrencyId))
                .ToListAsync(cancellationToken);

        var existingRatesByTargetCurrencyId = existingRates
            .GroupBy(rate => rate.TargetCurrencyId)
            .ToDictionary(group => group.Key, group => group.ToList());

        foreach (var conversionRate in conversionRates)
        {
            var targetCode = NormalizeCurrencyCode(conversionRate.Key);
            if (!targetCurrencyByCode.TryGetValue(targetCode, out var targetCurrency)) continue;

            if (existingRatesByTargetCurrencyId.TryGetValue(targetCurrency.Id, out var rates))
                foreach (var rate in rates)
                    rate.Rate = conversionRate.Value;
            else
                await DbSet.AddAsync(new ExchangeRate
                {
                    CompanyId = companyId,
                    Date = date,
                    SourceCurrencyId = sourceCurrency.Id,
                    TargetCurrencyId = targetCurrency.Id,
                    Rate = conversionRate.Value
                }, cancellationToken);
        }

        await Context.SaveChangesAsync(cancellationToken);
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