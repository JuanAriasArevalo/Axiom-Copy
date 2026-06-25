using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class LogEntryDataService : DataService<LogEntryDto>, ILogEntryDataService
{
    public LogEntryDataService(HttpClient httpClient) : base(httpClient, "api/logentries")
    {
    }
}
