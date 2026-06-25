namespace Axiom.Shared.Models;

public class CompanyDto : AuditableDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long CountryId { get; set; }
    public long BaseCurrencyId { get; set; }
    public long? DefaultPriceListId { get; set; }
}
