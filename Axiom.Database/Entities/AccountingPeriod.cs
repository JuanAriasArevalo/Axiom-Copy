using Axiom.Shared.Enums;

namespace Axiom.Database.Entities;

public class AccountingPeriod: BaseEntity
{
    public long CompanyId { get; set; }

    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }

    public string PeriodName { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public string Status { get; set; } = AccountingPeriodStatus.Open;

    public bool IsAdjustment { get; set; }

    public DateTime? ClosedAt { get; set; }
    public long? ClosedByUserId { get; set; }
    
    
    public Company Company { get; set; } = null!;
    public ICollection<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();
    public ICollection<AccountPeriodBalance> AccountBalances { get; set; } = new List<AccountPeriodBalance>();

}
