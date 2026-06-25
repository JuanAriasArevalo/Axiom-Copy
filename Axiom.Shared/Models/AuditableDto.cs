namespace Axiom.Shared.Models;

public abstract class AuditableDto : BaseDto
{
    public DateTime CreatedAt { get; set; }
    public long CreatedById { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public long? ModifiedById { get; set; }
}
