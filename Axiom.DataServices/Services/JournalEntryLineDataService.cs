using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class JournalEntryLineDataService : DataService<JournalEntryLineDto>, IJournalEntryLineDataService
{
    public JournalEntryLineDataService(HttpClient httpClient) : base(httpClient, "api/journalentrylines")
    {
    }
}
