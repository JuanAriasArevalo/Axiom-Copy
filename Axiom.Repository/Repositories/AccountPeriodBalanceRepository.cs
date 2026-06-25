using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class AccountPeriodBalanceRepository : Repository<AccountPeriodBalance>, IAccountPeriodBalanceRepository
{
    public AccountPeriodBalanceRepository(AxiomDbContext context) : base(context)
    {
    }
}
