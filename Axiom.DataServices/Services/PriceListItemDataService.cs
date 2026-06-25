using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class PriceListItemDataService : DataService<PriceListItemDto>, IPriceListItemDataService
{
    public PriceListItemDataService(HttpClient httpClient) : base(httpClient, "api/pricelistitems")
    {
    }
}
