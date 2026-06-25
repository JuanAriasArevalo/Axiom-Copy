using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class DocumentItemDataService : DataService<DocumentItemDto>, IDocumentItemDataService
{
    public DocumentItemDataService(HttpClient httpClient) : base(httpClient, "api/documentitems")
    {
    }
}
