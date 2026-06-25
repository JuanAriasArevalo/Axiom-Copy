using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class PriceListItemRepository : Repository<PriceListItem>, IPriceListItemRepository
{
    public PriceListItemRepository(AxiomDbContext context) : base(context)
    {
    }
}
