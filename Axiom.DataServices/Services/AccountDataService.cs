using System.Net.Http.Json;
using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class AccountDataService(HttpClient httpClient)
    : DataService<AccountingAccountDto>(httpClient, "api/accounts"), IAccountingAccountDataService
{
    public async Task<IEnumerable<AccountingAccountDto>> GetChartOfAccountsByCompany(long companyId)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<AccountingAccountDto>>(
            $"{_controllerName}/chartOfAccounts/{companyId}") ?? [];
    }
}
