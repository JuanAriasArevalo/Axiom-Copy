using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class DocumentAccountDetailRepository : Repository<DocumentAccountDetail>, IDocumentAccountDetailRepository
{
    public DocumentAccountDetailRepository(AxiomDbContext context) : base(context)
    {
    }
}
