using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class JournalEntryLineRepository : Repository<JournalEntryLine>, IJournalEntryLineRepository
{
    public JournalEntryLineRepository(AxiomDbContext context) : base(context)
    {
    }
}
