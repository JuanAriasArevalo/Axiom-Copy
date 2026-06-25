using AutoMapper;
using Axiom.Api.Authorization;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Authorization;

namespace Axiom.Api.Controllers;

[Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
public class UserCompanyRolesController : GenericController<UserCompanyRole, UserCompanyRoleDto>
{
    public UserCompanyRolesController(IUserCompanyRoleRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
