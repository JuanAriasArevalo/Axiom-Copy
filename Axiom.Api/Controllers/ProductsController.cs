using AutoMapper;
using Axiom.Shared.Models;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Api.Controllers;

public class ProductsController : GenericController<Product, ProductDto>
{
    public ProductsController(IProductRepository repository, IMapper mapper)
        : base(repository, mapper)
    {
    }
}
