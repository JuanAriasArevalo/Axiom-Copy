using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class ProductDataService : DataService<ProductDto>, IProductDataService
{
    public ProductDataService(HttpClient httpClient) 
        : base(httpClient, "api/products")
    {
    }
}
