using Axiom.Shared.Enums;

namespace Axiom.Database.Entities;

public class JournalEntry: BaseEntity
{
    public long CompanyId { get; set; }

    public long PeriodId { get; set; }

    public DateOnly EntryDate { get; set; }

    public string? Reference { get; set; }
    public string? Description { get; set; }

    public string Status { get; set; } = JournalEntryStatus.Draft;

    public string? SourceModule { get; set; }
    public long? SourceDocumentId { get; set; }

    public Company Company { get; set; } = null!;
    public AccountingPeriod Period { get; set; } = null!;
    public ICollection<JournalEntryLine> Lines { get; set; } = [];
}
