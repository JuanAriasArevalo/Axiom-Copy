namespace Axiom.Shared.Models;

public class AccountingPeriodsDto : AuditableDto, ICompanyScopedDto
{
    public long CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsAdjustment { get; set; }
    public DateTime? ClosedAt { get; set; }
    public long? ClosedByUserId { get; set; }
    public string? ClosedByUserFullName { get; set; }
}
