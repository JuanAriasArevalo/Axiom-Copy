using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class ApplicationRoleDataService : DataService<ApplicationRoleDto>, IApplicationRoleDataService
{
    public ApplicationRoleDataService(HttpClient httpClient) : base(httpClient, "api/applicationroles")
    {
    }
}
