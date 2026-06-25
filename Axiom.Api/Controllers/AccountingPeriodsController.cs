using AutoMapper;
using Axiom.Api.Services;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Enums;
using Axiom.Shared.Extensions;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

[Authorize]
public class AccountingPeriodsController(IAccountingPeriodRepository repository, IMapper mapper)
    : GenericController<AccountingPeriod, AccountingPeriodsDto>(repository, mapper)
{
    [HttpGet("getByCompanyId/{companyId:long}/{fiscalYear:int}")]
    public async Task<ActionResult<IEnumerable<AccountingPeriodsDto>>> GetByCompanyId(
        long companyId,
        int fiscalYear,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var periodAccessProbe = new AccountingPeriod { CompanyId = companyId };
        if (!await companyAccessService.CanAccessAsync(User, periodAccessProbe))
            return Forbid();

        var periods = await repository.GetDtosByCompanyId(companyId, fiscalYear);

        return Ok(periods);
    }

    [HttpPost]
    public override async Task<ActionResult<AccountingPeriodsDto>> Create(AccountingPeriodsDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var entity = Mapper.Map<AccountingPeriod>(dto);
        if (!await companyAccessService.CanAccessAsync(User, entity))
            return Forbid();

        if (!ApplyClosedStatusValues(entity))
            return Forbid();

        await Repository.AddAsync(entity);
        var resultDto = Mapper.Map<AccountingPeriodsDto>(entity);

        return CreatedAtAction(nameof(GetById), new { id = resultDto.Id }, resultDto);
    }

    [HttpPut("{id:long}")]
    public override async Task<IActionResult> Update(long id, AccountingPeriodsDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        if (id != dto.Id)
            return BadRequest();

        var entity = await Repository.GetByIdAsync(id);
        if (entity is null)
            return NotFound();

        if (!await companyAccessService.CanAccessAsync(User, entity))
            return Forbid();

        var previousStatus = entity.Status;
        Mapper.Map(dto, entity);

        if (!await companyAccessService.CanAccessAsync(User, entity))
            return Forbid();

        if (!ApplyClosedStatusValues(entity, previousStatus))
            return Forbid();

        await Repository.UpdateAsync(entity);

        return NoContent();
    }

    private bool ApplyClosedStatusValues(AccountingPeriod period, string? previousStatus = null)
    {
        if (period.Status == AccountingPeriodStatus.Open)
        {
            period.ClosedAt = null;
            period.ClosedByUserId = null;
            return true;
        }

        if (previousStatus is AccountingPeriodStatus.Closed or AccountingPeriodStatus.Locked &&
            period.ClosedAt is not null &&
            period.ClosedByUserId is not null)
            return true;

        var userId = User.GetUserIdAsLong();
        if (userId is null)
            return false;

        period.ClosedAt = DateTime.UtcNow;
        period.ClosedByUserId = userId.Value;

        return true;
    }
}