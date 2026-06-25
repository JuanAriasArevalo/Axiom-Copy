namespace Axiom.Shared.Models;

public class DocumentDto : AuditableDto
{
    public long CompanyId { get; set; }
    public long DocumentTypeId { get; set; }
    public long? ClientId { get; set; }
    public long? VendorId { get; set; }
    public long? PriceListId { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; }
    public int AccountingState { get; set; }
    public long DocumentCurrencyId { get; set; }
    public decimal ConversionFactor { get; set; } = 1m;
    public decimal AmountInDocumentCurrency { get; set; }
    public decimal AmountInCompanyCurrency { get; set; }
}
