using System.Net.Http.Json;
using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class CompanyDataService(HttpClient httpClient)
    : DataService<CompanyDto>(httpClient, "api/companies"), ICompanyDataService
{
    public async Task<IEnumerable<CompanyDto>> GetByUserAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<CompanyDto>>($"{_controllerName}/GetByUser")
               ?? Enumerable.Empty<CompanyDto>();
    }
}