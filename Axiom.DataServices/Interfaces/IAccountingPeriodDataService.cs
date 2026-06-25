using Axiom.Shared.Models;

namespace Axiom.DataServices.Interfaces;

public interface IAccountingPeriodDataService : IDataService<AccountingPeriodsDto>
{
    Task<IEnumerable<AccountingPeriodsDto>> GetByCompanyIdAsync(long companyId, int fiscalYear = 0);
}
