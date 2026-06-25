namespace Axiom.Shared.Models;

public class PriceListDto : AuditableDto
{
    public long CompanyId { get; set; }
    public long CurrencyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public bool IsDefault { get; set; }
}
