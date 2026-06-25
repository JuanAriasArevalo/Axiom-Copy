namespace Axiom.Shared.Models;

public class DocumentTypeModuleEffectDto : AuditableDto
{
    public long DocumentTypeId { get; set; }
    public int Module { get; set; }
    public int Effect { get; set; }
}
