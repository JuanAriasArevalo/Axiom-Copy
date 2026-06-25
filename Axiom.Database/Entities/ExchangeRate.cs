namespace Axiom.Database.Entities;

public class ExchangeRate : BaseEntity
{
    public long CompanyId { get; set; }
    public DateOnly Date { get; set; }
    public long SourceCurrencyId { get; set; }
    public long TargetCurrencyId { get; set; }
    public decimal Rate { get; set; }

    public Company Company { get; set; } = null!;
    public Currency SourceCurrency { get; set; } = null!;
    public Currency TargetCurrency { get; set; } = null!;
}