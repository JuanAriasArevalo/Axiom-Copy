namespace Axiom.Shared.Models;

public class DocumentAccountDetailDto : AuditableDto
{
    public long DocumentId { get; set; }
    public long AccountId { get; set; }
    public decimal Amount { get; set; }
}
