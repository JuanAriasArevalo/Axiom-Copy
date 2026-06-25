using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class ClientsController : GenericController<Client, ClientDto>
{
    public ClientsController(IClientRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
