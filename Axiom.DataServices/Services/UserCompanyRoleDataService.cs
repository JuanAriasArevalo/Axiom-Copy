using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class UserCompanyRoleDataService : DataService<UserCompanyRoleDto>, IUserCompanyRoleDataService
{
    public UserCompanyRoleDataService(HttpClient httpClient) : base(httpClient, "api/usercompanyroles")
    {
    }
}
