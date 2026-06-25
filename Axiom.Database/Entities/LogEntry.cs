using Axiom.Database.Auditing;

namespace Axiom.Database.Entities;

public class LogEntry : IAuditableEntity
{
    public int Id { get; set; }
    public string? Message { get; set; }
    public string? MessageTemplate { get; set; }
    public string? Level { get; set; }
    public DateTime TimeStamp { get; set; }
    public string? Exception { get; set; }
    public string? Properties { get; set; }
    public string? OriginIP { get; set; }
    public string? LoggedUser { get; set; }
    public string? Client { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedById { get; set; } = AuditDefaults.SystemUserId;
    public DateTime? ModifiedAt { get; set; }
    public long? ModifiedById { get; set; }

    long IAuditableEntity.Id
    {
        get => Id;
        set => Id = checked((int)value);
    }
}
