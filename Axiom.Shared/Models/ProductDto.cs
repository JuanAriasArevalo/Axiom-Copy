namespace Axiom.Shared.Models;

public class ProductDto : AuditableDto
{
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsService { get; set; }
    public long AccountId { get; set; }
}
