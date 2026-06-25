using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class PriceListItemsController : GenericController<PriceListItem, PriceListItemDto>
{
    public PriceListItemsController(IPriceListItemRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
