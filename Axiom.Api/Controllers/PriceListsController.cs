using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class PriceListsController : GenericController<PriceList, PriceListDto>
{
    public PriceListsController(IPriceListRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
