using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class DocumentTypeModuleEffectRepository : Repository<DocumentTypeModuleEffect>, IDocumentTypeModuleEffectRepository
{
    public DocumentTypeModuleEffectRepository(AxiomDbContext context) : base(context)
    {
    }
}
