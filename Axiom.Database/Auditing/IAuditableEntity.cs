namespace Axiom.Database.Auditing;

public interface IAuditableEntity
{
    long Id { get; set; }
    DateTime CreatedAt { get; set; }
    long CreatedById { get; set; }
    DateTime? ModifiedAt { get; set; }
    long? ModifiedById { get; set; }
}
