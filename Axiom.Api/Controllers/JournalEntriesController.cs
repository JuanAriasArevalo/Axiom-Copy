using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class JournalEntriesController : GenericController<JournalEntry, JournalEntryDto>
{
    public JournalEntriesController(IJournalEntryRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
