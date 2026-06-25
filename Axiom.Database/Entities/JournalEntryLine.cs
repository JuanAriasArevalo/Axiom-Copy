namespace Axiom.Database.Entities;

public class JournalEntryLine: BaseEntity
{
    public long JournalEntryId { get; set; }
    public int LineNumber { get; set; }

    public long AccountId { get; set; }

    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }

    public string? Description { get; set; }

    public JournalEntry JournalEntry { get; set; } = null!;
    public AccountingAccount Account { get; set; } = null!;
}