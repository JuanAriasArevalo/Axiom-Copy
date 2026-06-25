using System.Net.Http.Json;
using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class AccountingPeriodDataService : DataService<AccountingPeriodsDto>, IAccountingPeriodDataService
{
    public AccountingPeriodDataService(HttpClient httpClient) : base(httpClient, "api/accountingperiods")
    {
    }

    public async Task<IEnumerable<AccountingPeriodsDto>> GetByCompanyIdAsync(long companyId, int fiscalYear = 0)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<AccountingPeriodsDto>>(
                   $"{_controllerName}/getByCompanyId/{companyId}/{fiscalYear}")
               ?? Enumerable.Empty<AccountingPeriodsDto>();
    }
}
