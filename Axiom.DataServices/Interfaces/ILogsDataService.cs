using Axiom.Shared.Models;

namespace Axiom.DataServices.Interfaces;

public interface ILogsDataService
{
    Task PostLogAsync(LogRequestDto request);
}
