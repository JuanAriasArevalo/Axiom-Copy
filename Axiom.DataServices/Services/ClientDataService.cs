using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class ClientDataService : DataService<ClientDto>, IClientDataService
{
    public ClientDataService(HttpClient httpClient) : base(httpClient, "api/clients")
    {
    }
}
