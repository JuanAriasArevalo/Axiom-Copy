using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class ProductStandardCostsController : GenericController<ProductStandardCost, ProductStandardCostDto>
{
    public ProductStandardCostsController(IProductStandardCostRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
