using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class DocumentTypeDataService : DataService<DocumentTypeDto>, IDocumentTypeDataService
{
    public DocumentTypeDataService(HttpClient httpClient) : base(httpClient, "api/documenttypes")
    {
    }
}
