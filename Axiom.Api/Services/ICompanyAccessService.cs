using System.Security.Claims;

namespace Axiom.Api.Services;

public interface ICompanyAccessService
{
    Task<bool> IsSysAdminAsync(ClaimsPrincipal user);
    Task<IReadOnlySet<long>> GetAccessibleCompanyIdsAsync(ClaimsPrincipal user);
    Task<bool> IsCompanyMemberAsync(ClaimsPrincipal user, long companyId);
    Task<IEnumerable<TEntity>> FilterAccessibleAsync<TEntity>(ClaimsPrincipal user, IEnumerable<TEntity> entities)
        where TEntity : class;
    Task<bool> CanAccessAsync<TEntity>(ClaimsPrincipal user, TEntity entity)
        where TEntity : class;
}
