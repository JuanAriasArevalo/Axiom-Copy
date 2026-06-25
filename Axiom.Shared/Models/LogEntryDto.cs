namespace Axiom.Shared.Models;

public class LogEntryDto : AuditableDto
{
    public string? Message { get; set; }
    public string? MessageTemplate { get; set; }
    public string? Level { get; set; }
    public DateTime TimeStamp { get; set; }
    public string? Exception { get; set; }
    public string? Properties { get; set; }
    public string? OriginIP { get; set; }
    public string? LoggedUser { get; set; }
    public string? Client { get; set; }
}
