using Axiom.Shared.Models;

namespace Axiom.DataServices.Interfaces;

public interface IAccountingAccountDataService : IDataService<AccountingAccountDto>
{
    Task<IEnumerable<AccountingAccountDto>> GetChartOfAccountsByCompany(long companyId);
}
