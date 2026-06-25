using Axiom.Database.Auditing;

namespace Axiom.Database.Entities;

public abstract class AuditableEntity : IAuditableEntity
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedById { get; set; } = AuditDefaults.SystemUserId;
    public DateTime? ModifiedAt { get; set; }
    public long? ModifiedById { get; set; }
}
