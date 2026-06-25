namespace Axiom.Shared.Models;

public class AccountPeriodBalanceDto : AuditableDto
{
    public long PeriodId { get; set; }
    public long AccountId { get; set; }
    public decimal OpeningDebit { get; set; }
    public decimal OpeningCredit { get; set; }
    public decimal PeriodDebit { get; set; }
    public decimal PeriodCredit { get; set; }
    public decimal ClosingDebit { get; set; }
    public decimal ClosingCredit { get; set; }
    public DateTime? LastCalculatedAt { get; set; }
    public decimal NetMovement => PeriodDebit - PeriodCredit;
    public decimal NetClosing => ClosingDebit - ClosingCredit;
}
