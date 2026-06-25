using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class CurrencyDataService : DataService<CurrencyDto>, ICurrencyDataService
{
    public CurrencyDataService(HttpClient httpClient) : base(httpClient, "api/currencies")
    {
    }
}
