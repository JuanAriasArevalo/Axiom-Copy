using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class ProductStandardCostRepository : Repository<ProductStandardCost>, IProductStandardCostRepository
{
    public ProductStandardCostRepository(AxiomDbContext context) : base(context)
    {
    }
}
