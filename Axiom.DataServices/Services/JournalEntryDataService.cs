using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class JournalEntryDataService : DataService<JournalEntryDto>, IJournalEntryDataService
{
    public JournalEntryDataService(HttpClient httpClient) : base(httpClient, "api/journalentries")
    {
    }
}
