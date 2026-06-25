using AutoMapper;
using Axiom.Api.Services;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Axiom.Repository.Interfaces;

namespace Axiom.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public abstract class GenericController<TEntity, TDto> : ControllerBase
    where TEntity : class
    where TDto : BaseDto
{
    protected readonly IRepository<TEntity> Repository;
    protected readonly IMapper Mapper;

    protected GenericController(IRepository<TEntity> repository, IMapper mapper)
    {
        Repository = repository;
        Mapper = mapper;
    }

    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TDto>>> GetAll(
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var entities = await Repository.GetAllAsync();
        var accessibleEntities = await companyAccessService.FilterAccessibleAsync(User, entities);
        return Ok(Mapper.Map<IEnumerable<TDto>>(accessibleEntities));
    }

    [HttpGet("{id}")]
    public virtual async Task<ActionResult<TDto>> GetById(
        long id,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var entity = await Repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        if (!await companyAccessService.CanAccessAsync(User, entity)) return Forbid();
        return Ok(Mapper.Map<TDto>(entity));
    }

    [HttpPost]
    public virtual async Task<ActionResult<TDto>> Create(
        TDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var entity = Mapper.Map<TEntity>(dto);
        if (!await companyAccessService.CanAccessAsync(User, entity)) return Forbid();
        await Repository.AddAsync(entity);
        var resultDto = Mapper.Map<TDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = resultDto.Id }, resultDto);
    }

    [HttpPut("{id}")]
    public virtual async Task<IActionResult> Update(
        long id,
        TDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        if (id != dto.Id) return BadRequest();
        var entity = await Repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        if (!await companyAccessService.CanAccessAsync(User, entity)) return Forbid();
        Mapper.Map(dto, entity);
        if (!await companyAccessService.CanAccessAsync(User, entity)) return Forbid();
        await Repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(
        long id,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var entity = await Repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        if (!await companyAccessService.CanAccessAsync(User, entity)) return Forbid();
        await Repository.DeleteAsync(id);
        return NoContent();
    }
}
