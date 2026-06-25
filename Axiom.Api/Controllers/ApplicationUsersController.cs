using AutoMapper;
using Axiom.Api.Authorization;
using Axiom.Api.Services;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Extensions;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

[Authorize]
public class ApplicationUsersController(IApplicationUserRepository repository, IMapper mapper)
    : GenericController<ApplicationUser, ApplicationUserDto>(repository, mapper)
{
    [HttpGet("getUserInfo/{userEmail}")]
    public async Task<ActionResult<UserInfoDto>> GetUserInfo(
        string userEmail,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var currentEmail = User.GetEmail();
        var isSysAdmin = await companyAccessService.IsSysAdminAsync(User);
        if (!isSysAdmin && !string.Equals(currentEmail, userEmail, StringComparison.OrdinalIgnoreCase))
            return Forbid();

        var userInfo = await repository.GetUserInfo(userEmail);
        if (userInfo is null)
            return NotFound();

        return Ok(userInfo);
    }

    [HttpPost("setDefaultCompany/{companyId}")]
    public async Task<ActionResult<bool>> SetUserDefaultCompany(long companyId,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        var userId = User.GetUserIdAsLong();
        if (userId is null)
            return Unauthorized();

        var isSysAdmin = await companyAccessService.IsSysAdminAsync(User);
        if (!isSysAdmin && !await companyAccessService.IsCompanyMemberAsync(User, companyId))
            return Forbid();

        var result = await repository.SetUserDefaultCompany(userId.Value, companyId);
        if (!result)
            return NotFound();

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
    public override Task<ActionResult<IEnumerable<ApplicationUserDto>>> GetAll(
        [FromServices] ICompanyAccessService companyAccessService)
    {
        return base.GetAll(companyAccessService);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
    public override Task<ActionResult<ApplicationUserDto>> GetById(
        long id,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        return base.GetById(id, companyAccessService);
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
    public override Task<ActionResult<ApplicationUserDto>> Create(
        ApplicationUserDto dto,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        return base.Create(dto, companyAccessService);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = AuthorizationPolicyNames.SysAdmin)]
    public override Task<IActionResult> Update(
        long id,
        ApplicationUserDto dto,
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
