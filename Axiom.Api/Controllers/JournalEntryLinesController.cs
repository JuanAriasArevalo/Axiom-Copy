using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class JournalEntryLinesController : GenericController<JournalEntryLine, JournalEntryLineDto>
{
    public JournalEntryLinesController(IJournalEntryLineRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
