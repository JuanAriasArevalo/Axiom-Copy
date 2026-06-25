namespace Axiom.Shared.Models;

public class JournalEntryDto : AuditableDto
{
    public long CompanyId { get; set; }
    public long PeriodId { get; set; }
    public DateOnly EntryDate { get; set; }
    public string? Reference { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? SourceModule { get; set; }
    public long? SourceDocumentId { get; set; }
}
