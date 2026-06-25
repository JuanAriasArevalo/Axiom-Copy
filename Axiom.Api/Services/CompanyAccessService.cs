using System.Reflection;
using System.Security.Claims;
using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Shared.Authorization;
using Axiom.Shared.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Axiom.Api.Services;

public class CompanyAccessService(AxiomDbContext dbContext) : ICompanyAccessService
{
    private static readonly PropertyInfo? CompanyIdProperty = typeof(Company).GetProperty(nameof(Company.Id));

    public async Task<bool> IsSysAdminAsync(ClaimsPrincipal user)
    {
        var userId = user.GetUserIdAsLong();
        return userId is not null && await IsInGlobalRoleAsync(userId.Value, RoleNames.SysAdmin);
    }

    public async Task<bool> IsCompanyMemberAsync(ClaimsPrincipal user, long companyId)
    {
        var userId = user.GetUserIdAsLong();
        if (userId is null)
        {
            return false;
        }

        return await dbContext.UserCompanyRoles
            .AnyAsync(role => role.UserId == userId.Value && role.CompanyId == companyId);
    }

    public async Task<IReadOnlySet<long>> GetAccessibleCompanyIdsAsync(ClaimsPrincipal user)
    {
        var userId = user.GetUserIdAsLong();
        if (userId is null)
        {
            return new HashSet<long>();
        }

        var sysAdminRoleId = (await dbContext.Roles
                .FirstOrDefaultAsync(r => r.Name == RoleNames.SysAdmin))?
            .Id ?? 0;

        var isSysAdmin = await dbContext.UserRoles
            .AnyAsync(r => r.UserId == userId.Value && r.RoleId == sysAdminRoleId);

        var companyIds = await dbContext.UserCompanyRoles
            .Where(role =>
                isSysAdmin ||
                (role.UserId == userId.Value
                 && (role.RoleName == CompanyRoleNames.CompanyAdmin
                     || (role.CompanyId == AccessDefaults.DemoCompanyId && role.RoleName == CompanyRoleNames.Guest))))
            .Select(role => role.CompanyId)
            .ToListAsync();

        if (!isSysAdmin || await IsInGlobalRoleAsync(userId.Value, RoleNames.Guest))
        {
            companyIds.Add(AccessDefaults.DemoCompanyId);
        }

        return companyIds.ToHashSet();
    }

    public async Task<IEnumerable<TEntity>> FilterAccessibleAsync<TEntity>(
        ClaimsPrincipal user,
        IEnumerable<TEntity> entities)
        where TEntity : class
    {
        var entityList = entities.ToList();
        if (!RequiresCompanyAccess(typeof(TEntity)) || await IsSysAdminAsync(user))
        {
            return entityList;
        }

        var accessibleCompanyIds = await GetAccessibleCompanyIdsAsync(user);
        var accessibleEntities = new List<TEntity>();
        foreach (var entity in entityList)
        {
            var companyId = await ResolveCompanyIdAsync(entity);
            if (companyId is not null && accessibleCompanyIds.Contains(companyId.Value))
            {
                accessibleEntities.Add(entity);
            }
        }

        return accessibleEntities;
    }

    public async Task<bool> CanAccessAsync<TEntity>(ClaimsPrincipal user, TEntity entity)
        where TEntity : class
    {
        if (!RequiresCompanyAccess(typeof(TEntity)) || await IsSysAdminAsync(user))
        {
            return true;
        }

        var companyId = await ResolveCompanyIdAsync(entity);
        if (companyId is null)
        {
            return false;
        }

        var accessibleCompanyIds = await GetAccessibleCompanyIdsAsync(user);
        return accessibleCompanyIds.Contains(companyId.Value);
    }

    private async Task<bool> IsInGlobalRoleAsync(long userId, string roleName)
    {
        var normalizedRoleName = roleName.ToUpperInvariant();
        return await dbContext.UserRoles
            .Join(
                dbContext.Roles,
                userRole => userRole.RoleId,
                role => role.Id,
                (userRole, role) => new { userRole.UserId, role.NormalizedName })
            .AnyAsync(userRole => userRole.UserId == userId && userRole.NormalizedName == normalizedRoleName);
    }

    private static bool RequiresCompanyAccess(Type entityType)
    {
        return entityType == typeof(Company)
            || GetCompanyIdProperty(entityType) is not null
            || entityType == typeof(AccountPeriodBalance)
            || entityType == typeof(JournalEntryLine)
            || entityType == typeof(DocumentItem)
            || entityType == typeof(DocumentAccountDetail)
            || entityType == typeof(PriceListItem)
            || entityType == typeof(DocumentTypeModuleEffect);
    }

    private async Task<long?> ResolveCompanyIdAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        if (entity is Company company)
        {
            return company.Id;
        }

        var property = GetCompanyIdProperty(typeof(TEntity));
        var value = property?.GetValue(entity);
        if (value is long longValue)
        {
            return longValue;
        }

        return entity switch
        {
            AccountPeriodBalance balance => await dbContext.AccountingPeriods
                .Where(period => period.Id == balance.PeriodId)
                .Select(period => (long?)period.CompanyId)
                .FirstOrDefaultAsync(),
            JournalEntryLine line => await dbContext.JournalEntries
                .Where(entry => entry.Id == line.JournalEntryId)
                .Select(entry => (long?)entry.CompanyId)
                .FirstOrDefaultAsync(),
            DocumentItem item => await dbContext.Documents
                .Where(document => document.Id == item.DocumentId)
                .Select(document => (long?)document.CompanyId)
                .FirstOrDefaultAsync(),
            DocumentAccountDetail detail => await dbContext.Documents
                .Where(document => document.Id == detail.DocumentId)
                .Select(document => (long?)document.CompanyId)
                .FirstOrDefaultAsync(),
            PriceListItem item => await dbContext.PriceLists
                .Where(priceList => priceList.Id == item.PriceListId)
                .Select(priceList => (long?)priceList.CompanyId)
                .FirstOrDefaultAsync(),
            DocumentTypeModuleEffect effect => await dbContext.DocumentTypes
                .Where(documentType => documentType.Id == effect.DocumentTypeId)
                .Select(documentType => (long?)documentType.CompanyId)
                .FirstOrDefaultAsync(),
            _ => null
        };
    }

    private static PropertyInfo? GetCompanyIdProperty(Type entityType)
    {
        return entityType == typeof(Company)
            ? CompanyIdProperty
            : entityType.GetProperty("CompanyId", BindingFlags.Instance | BindingFlags.Public);
    }

}
