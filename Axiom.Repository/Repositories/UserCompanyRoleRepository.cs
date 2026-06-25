using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class UserCompanyRoleRepository : Repository<UserCompanyRole>, IUserCompanyRoleRepository
{
    public UserCompanyRoleRepository(AxiomDbContext context) : base(context)
    {
    }
}
