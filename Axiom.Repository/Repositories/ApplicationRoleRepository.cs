using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class ApplicationRoleRepository : Repository<ApplicationRole>, IApplicationRoleRepository
{
    public ApplicationRoleRepository(AxiomDbContext context) : base(context)
    {
    }
}
