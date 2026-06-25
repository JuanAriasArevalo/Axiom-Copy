namespace Axiom.Shared.Models;

public class ExchangeRateDto : AuditableDto
{
    public long CompanyId { get; set; }
    public DateOnly Date { get; set; }
    public long SourceCurrencyId { get; set; }
    public long TargetCurrencyId { get; set; }
    public decimal Rate { get; set; }
}