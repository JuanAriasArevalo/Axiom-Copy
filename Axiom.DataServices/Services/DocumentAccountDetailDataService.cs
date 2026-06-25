using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class DocumentAccountDetailDataService : DataService<DocumentAccountDetailDto>, IDocumentAccountDetailDataService
{
    public DocumentAccountDetailDataService(HttpClient httpClient) : base(httpClient, "api/documentaccountdetails")
    {
    }
}
