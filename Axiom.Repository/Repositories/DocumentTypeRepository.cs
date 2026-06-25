using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class DocumentTypeRepository : Repository<DocumentType>, IDocumentTypeRepository
{
    public DocumentTypeRepository(AxiomDbContext context) : base(context)
    {
    }
}
