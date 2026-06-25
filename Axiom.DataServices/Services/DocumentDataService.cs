using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class DocumentDataService : DataService<DocumentDto>, IDocumentDataService
{
    public DocumentDataService(HttpClient httpClient) : base(httpClient, "api/documents")
    {
    }
}
