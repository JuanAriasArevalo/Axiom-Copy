using Axiom.Shared.Models;

namespace Axiom.DataServices.Interfaces;

public interface IApplicationUserDataService : IDataService<ApplicationUserDto>
{
    Task<UserInfoDto?> GetUserInfo(string userEmail);
    Task<bool> SetDefaultCompany(long companyId);
}
