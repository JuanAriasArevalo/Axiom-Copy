using Axiom.Shared.Models;

namespace Axiom.DataServices.Interfaces;

public interface IExchangeRateDataService : IDataService<ExchangeRateDto>
{
    Task<decimal> GetExchangeRateAsync(long companyId, string sourceCurrencyCode, string targetCurrencyCode);
}