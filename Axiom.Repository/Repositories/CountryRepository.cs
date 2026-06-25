using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class CountryRepository : Repository<Country>, ICountryRepository
{
    public CountryRepository(AxiomDbContext context) : base(context)
    {
    }
}
