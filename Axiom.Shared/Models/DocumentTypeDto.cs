namespace Axiom.Shared.Models;

public class DocumentTypeDto : AuditableDto
{
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long CounterAccountId { get; set; }
    public long CurrencyId { get; set; }
}
