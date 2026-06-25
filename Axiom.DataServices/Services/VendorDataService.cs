using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class VendorDataService : DataService<VendorDto>, IVendorDataService
{
    public VendorDataService(HttpClient httpClient) : base(httpClient, "api/vendors")
    {
    }
}
