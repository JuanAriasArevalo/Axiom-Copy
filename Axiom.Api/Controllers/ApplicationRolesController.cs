using AutoMapper;
using Axiom.Api.Authorization;
using Axiom.Api.Services;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Authorization;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

[Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
public class ApplicationRolesController : GenericController<ApplicationRole, ApplicationRoleDto>
{
    public ApplicationRolesController(IApplicationRoleRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }

    [HttpPost]
    public override Task<ActionResult<ApplicationRoleDto>> Create(
        ApplicationRoleDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        if (IsCompanyOnlyRole(dto))
        {
            return Task.FromResult<ActionResult<ApplicationRoleDto>>(
                BadRequest($"{CompanyRoleNames.CompanyAdmin} is a company role and cannot be created as a global role."));
        }

        return base.Create(dto, companyAccessService);
    }

    [HttpPut("{id}")]
    public override Task<IActionResult> Update(
        long id,
        ApplicationRoleDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        if (IsCompanyOnlyRole(dto))
        {
            return Task.FromResult<IActionResult>(
                BadRequest($"{CompanyRoleNames.CompanyAdmin} is a company role and cannot be saved as a global role."));
        }

        return base.Update(id, dto, companyAccessService);
    }

    private static bool IsCompanyOnlyRole(ApplicationRoleDto dto)
    {
        return string.Equals(dto.Name, CompanyRoleNames.CompanyAdmin, StringComparison.OrdinalIgnoreCase)
            || string.Equals(dto.NormalizedName, CompanyRoleNames.CompanyAdmin.ToUpperInvariant(), StringComparison.OrdinalIgnoreCase);
    }
}
