using AutoMapper;
using Axiom.Api.Services;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

public class AccountsController : GenericController<AccountingAccount, AccountingAccountDto>
{
    private readonly IAccountRepository _accountRepository;

    public AccountsController(IAccountRepository repository, IMapper mapper) : base(repository, mapper)
    {
        _accountRepository = repository;
    }

    [HttpPost]
    public override async Task<ActionResult<AccountingAccountDto>> Create(
        AccountingAccountDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var entity = Mapper.Map<AccountingAccount>(dto);
        if (!await companyAccessService.CanAccessAsync(User, entity))
            return Forbid();

        var validationMessage = await ValidateParentAccountAsync(dto);
        if (validationMessage is not null)
            return InvalidParentAccount(validationMessage);

        await Repository.AddAsync(entity);
        var resultDto = Mapper.Map<AccountingAccountDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = resultDto.Id }, resultDto);
    }

    [HttpPut("{id:long}")]
    public override async Task<IActionResult> Update(
        long id,
        AccountingAccountDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        if (id != dto.Id)
            return BadRequest();

        var entity = await Repository.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        if (!await companyAccessService.CanAccessAsync(User, entity))
            return Forbid();

        var requestedEntity = Mapper.Map<AccountingAccount>(dto);
        if (!await companyAccessService.CanAccessAsync(User, requestedEntity))
            return Forbid();

        var validationMessage = await ValidateParentAccountAsync(dto);
        if (validationMessage is not null)
            return InvalidParentAccount(validationMessage);

        Mapper.Map(dto, entity);
        await Repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpGet("chartOfAccounts/{companyId:long}")]
    public async Task<ActionResult<IEnumerable<AccountingAccountDto>>> GetChartOfAccountsByCompany(
        long companyId,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var accountAccessProbe = new AccountingAccount { CompanyId = companyId };
        if (!await companyAccessService.CanAccessAsync(User, accountAccessProbe))
            return Forbid();

        var accounts = await _accountRepository.GetChartOfAccountsByCompany(companyId);
        return Ok(Mapper.Map<IEnumerable<AccountingAccountDto>>(accounts));
    }

    private async Task<string?> ValidateParentAccountAsync(AccountingAccountDto account)
    {
        if (string.IsNullOrWhiteSpace(account.Code))
            return "Account code is required.";

        if (account.Id != 0 && account.ParentAccountId == account.Id)
            return "An account cannot be its own parent.";

        if (account.Code.Length == 1 && account.ParentAccountId is not null)
            return "Root accounts cannot have a parent account.";

        if (account.Code.Length > 1 && account.ParentAccountId is null)
            return "Child accounts must have a parent account.";

        if (account.ParentAccountId is null)
            return null;

        var accounts = (await _accountRepository.GetChartOfAccountsByCompany(account.CompanyId)).ToList();
        var parentAccount = accounts.FirstOrDefault(candidate => candidate.Id == account.ParentAccountId);

        if (parentAccount is null)
            return "Parent account must belong to the same company.";

        if (!account.Code.StartsWith(parentAccount.Code, StringComparison.Ordinal))
            return "Account code must start with the parent account code.";

        var parentId = parentAccount.ParentAccountId;
        var visitedAccountIds = new HashSet<long> { parentAccount.Id };

        while (parentId is not null)
        {
            if (parentId == account.Id)
                return "An account cannot use one of its descendants as parent.";

            if (!visitedAccountIds.Add(parentId.Value))
                return "The account hierarchy contains a cycle.";

            parentId = accounts.FirstOrDefault(candidate => candidate.Id == parentId)?.ParentAccountId;
        }

        return null;
    }

    private BadRequestObjectResult InvalidParentAccount(string message)
    {
        ModelState.AddModelError(nameof(AccountingAccountDto.ParentAccountId), message);
        return BadRequest(ModelState);
    }
}
