using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class ProductStandardCostDataService : DataService<ProductStandardCostDto>, IProductStandardCostDataService
{
    public ProductStandardCostDataService(HttpClient httpClient) : base(httpClient, "api/productstandardcosts")
    {
    }
}
