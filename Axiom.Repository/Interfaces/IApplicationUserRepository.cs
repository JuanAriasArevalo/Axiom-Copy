using Axiom.Database.Entities;
using Axiom.Shared.Models;

namespace Axiom.Repository.Interfaces;

public interface IApplicationUserRepository : IRepository<ApplicationUser>
{
    Task<UserInfoDto?> GetUserInfo(string userEmail);
    Task<bool> SetUserDefaultCompany(long userId, long companyId);
}
