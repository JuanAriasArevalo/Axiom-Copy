using Axiom.Api.Services;
using Microsoft.AspNetCore.Authorization;

namespace Axiom.Api.Authorization;

public sealed class SysAdminRequirement : IAuthorizationRequirement;

public sealed class SysAdminAuthorizationHandler(ICompanyAccessService companyAccessService)
    : AuthorizationHandler<SysAdminRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        SysAdminRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated == true
            && await companyAccessService.IsSysAdminAsync(context.User))
        {
            context.Succeed(requirement);
        }
    }
}
