using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class DocumentTypeModuleEffectDataService : DataService<DocumentTypeModuleEffectDto>, IDocumentTypeModuleEffectDataService
{
    public DocumentTypeModuleEffectDataService(HttpClient httpClient) : base(httpClient, "api/documenttypemoduleeffects")
    {
    }
}
