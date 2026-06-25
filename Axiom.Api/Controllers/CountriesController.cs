using AutoMapper;
using Axiom.Api.Authorization;
using Axiom.Api.Services;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

public class CountriesController : GenericController<Country, CountryDto>
{
    public CountriesController(ICountryRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
    public override Task<ActionResult<CountryDto>> Create(
        CountryDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        return base.Create(dto, companyAccessService);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
    public override Task<IActionResult> Update(
        long id,
        CountryDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        return base.Update(id, dto, companyAccessService);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
    public override Task<IActionResult> Delete(
        long id,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        return base.Delete(id, companyAccessService);
    }
}
