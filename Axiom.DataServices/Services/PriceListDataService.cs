using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class PriceListDataService : DataService<PriceListDto>, IPriceListDataService
{
    public PriceListDataService(HttpClient httpClient) : base(httpClient, "api/pricelists")
    {
    }
}
