using Axiom.Database.Entities;

namespace Axiom.Repository.Interfaces;

public interface IAccountRepository : IRepository<AccountingAccount>
{
    Task<IEnumerable<AccountingAccount>> GetChartOfAccountsByCompany(long companyId);
}
