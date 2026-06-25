using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;

namespace Axiom.Repository.Repositories;

public class LogEntryRepository : Repository<LogEntry>, ILogEntryRepository
{
    public LogEntryRepository(AxiomDbContext context) : base(context)
    {
    }
}
