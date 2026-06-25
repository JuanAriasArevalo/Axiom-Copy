using Axiom.Database.Entities;
using Axiom.Shared.Models;

namespace Axiom.Repository.Interfaces;

public interface IAccountingPeriodRepository : IRepository<AccountingPeriod>
{
    Task<List<AccountingPeriodsDto>> GetDtosByCompanyId(long companyId, int fiscalYear = 0);
}
