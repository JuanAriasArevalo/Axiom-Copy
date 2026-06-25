using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Extensions;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

public class CompaniesController(ICompanyRepository repository, IMapper mapper)
    : GenericController<Company, CompanyDto>(repository, mapper)
{
    [HttpGet("GetByUser")]
    public async Task<ActionResult<IEnumerable<CompanyDto>>> GetByUser()
    {
        var userId = User.GetUserIdAsLong();
        if (userId is null)
            return Unauthorized();

        var companies = await repository.GetCompaniesByUser(userId.Value);

        return Ok(companies.Select(c => Mapper.Map<CompanyDto>(c)));
    }
}