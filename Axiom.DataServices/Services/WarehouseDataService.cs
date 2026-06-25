using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class WarehouseDataService : DataService<WarehouseDto>, IWarehouseDataService
{
    public WarehouseDataService(HttpClient httpClient) : base(httpClient, "api/warehouses")
    {
    }
}
