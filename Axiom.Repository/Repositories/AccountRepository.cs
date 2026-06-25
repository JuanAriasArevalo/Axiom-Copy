using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Axiom.Repository.Repositories;

public class AccountRepository(AxiomDbContext context) : Repository<AccountingAccount>(context), IAccountRepository
{
    public async Task<IEnumerable<AccountingAccount>> GetChartOfAccountsByCompany(long companyId)
    {
        var results = await DbSet
            .AsNoTracking()
            .Where(account => account.CompanyId == companyId)
            .OrderBy(account => account.Code)
            .ToListAsync();

        return results;
    }
}