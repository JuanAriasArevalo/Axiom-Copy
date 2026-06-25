using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class CurrencyRepository : Repository<Currency>, ICurrencyRepository
{
    public CurrencyRepository(AxiomDbContext context) : base(context)
    {
    }
}
