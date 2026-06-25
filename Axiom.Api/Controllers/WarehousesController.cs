using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class WarehousesController : GenericController<Warehouse, WarehouseDto>
{
    public WarehousesController(IWarehouseRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
