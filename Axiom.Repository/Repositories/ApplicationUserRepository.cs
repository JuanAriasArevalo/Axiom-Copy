using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Authorization;
using Axiom.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace Axiom.Repository.Repositories;

public class ApplicationUserRepository(AxiomDbContext context)
    : Repository<ApplicationUser>(context), IApplicationUserRepository
{
    public async Task<UserInfoDto?> GetUserInfo(string userEmail)
    {
        var user = await DbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(u =>
                u.Email == userEmail ||
                u.UserName == userEmail);

        if (user is null)
            return null;

        var company = await Context.Companies
            .AsNoTracking()
            .Where(c => c.Id == user.DefaultCompanyId)
            .Select(c => new LookupDto
            {
                Id = c.Id,
                Code = c.Code,
                Description = c.Name
            })
            .FirstOrDefaultAsync();

        var isSysAdmin = await Context.UserRoles
            .Join(Context.Roles,
                userRole => userRole.RoleId,
                role => role.Id,
                (userRole, role) => new { userRole.UserId, role.NormalizedName })
            .AnyAsync(x =>
                x.UserId == user.Id &&
                x.NormalizedName == RoleNames.SysAdmin.ToUpperInvariant());

        var isCompanyAdmin = await Context.UserCompanyRoles
            .AsNoTracking()
            .AnyAsync(r =>
                r.UserId == user.Id &&
                r.CompanyId == user.DefaultCompanyId &&
                r.RoleName == CompanyRoleNames.CompanyAdmin);

        return new UserInfoDto
        {
            Id = user.Id,
            UserEmail = user.Email,
            UserFullName = user.FullName,
            UserPictureUrl = user.ProfilePictureUrl,
            DefaultCompany = company,
            IsSystemAdmin = isSysAdmin,
            IsCompanyAdmin = isCompanyAdmin
        };
    }

    public async Task<bool> SetUserDefaultCompany(long userId, long companyId)
    {
        var user = await DbSet.FirstOrDefaultAsync(f => f.Id == userId);
        if (user is null)
            return false;

        if (!await Context.Companies.AnyAsync(a => a.Id == companyId))
            return false;

        user.DefaultCompanyId = companyId;
        await Context.SaveChangesAsync();
        return true;
    }
}