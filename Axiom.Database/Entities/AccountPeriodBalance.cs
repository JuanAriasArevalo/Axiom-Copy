namespace Axiom.Database.Entities;

public class AccountPeriodBalance: BaseEntity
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

    public AccountingPeriod Period { get; set; } = null!;
    public AccountingAccount Account { get; set; } = null!;
}
