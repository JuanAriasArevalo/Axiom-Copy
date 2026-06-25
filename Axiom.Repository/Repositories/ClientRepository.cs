using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class ClientRepository : Repository<Client>, IClientRepository
{
    public ClientRepository(AxiomDbContext context) : base(context)
    {
    }
}
