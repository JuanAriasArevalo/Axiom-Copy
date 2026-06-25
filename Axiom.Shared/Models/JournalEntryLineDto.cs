namespace Axiom.Shared.Models;

public class JournalEntryLineDto : AuditableDto
{
    public long JournalEntryId { get; set; }
    public int LineNumber { get; set; }
    public long AccountId { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? Description { get; set; }
}
