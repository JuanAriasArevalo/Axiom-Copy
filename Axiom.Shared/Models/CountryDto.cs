namespace Axiom.Shared.Models;

public class CountryDto : AuditableDto
{
    public string Code2 { get; set; } = string.Empty;
    public string Code3 { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string OfficialName { get; set; } = string.Empty;
    public long DefaultCurrencyId { get; set; }
    
    public CurrencyDto DefaultCurrency { get; set; } = null!;
}
