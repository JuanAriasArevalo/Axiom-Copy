using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class AccountPeriodBalanceDataService : DataService<AccountPeriodBalanceDto>, IAccountPeriodBalanceDataService
{
    public AccountPeriodBalanceDataService(HttpClient httpClient) : base(httpClient, "api/accountperiodbalances")
    {
    }
}
