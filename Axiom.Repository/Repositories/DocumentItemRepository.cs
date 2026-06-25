using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class DocumentItemRepository : Repository<DocumentItem>, IDocumentItemRepository
{
    public DocumentItemRepository(AxiomDbContext context) : base(context)
    {
    }
}
