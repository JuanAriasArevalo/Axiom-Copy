using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AxiomDbContext context) : base(context)
    {
    }
}
