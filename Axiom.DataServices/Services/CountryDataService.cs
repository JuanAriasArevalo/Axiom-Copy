using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class CountryDataService : DataService<CountryDto>, ICountryDataService
{
    public CountryDataService(HttpClient httpClient) : base(httpClient, "api/countries")
    {
    }
}
