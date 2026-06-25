using Axiom.Database.Enums;

namespace Axiom.Database.Entities;

public class Document : BaseEntity
{
    public long CompanyId { get; set; }
    public long DocumentTypeId { get; set; }
    public long? ClientId { get; set; }
    public long? VendorId { get; set; }
    public long? PriceListId { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; }
    public DocumentAccountingState AccountingState { get; set; } = DocumentAccountingState.Pending;
    public long DocumentCurrencyId { get; set; }
    public decimal ConversionFactor { get; set; } = 1m;
    public decimal AmountInDocumentCurrency { get; set; }
    public decimal AmountInCompanyCurrency { get; set; }

    public Company? Company { get; set; }
    public DocumentType? DocumentType { get; set; }
    public Client? Client { get; set; }
    public Vendor? Vendor { get; set; }
    public PriceList? PriceList { get; set; }
    public Currency? DocumentCurrency { get; set; }
    public ICollection<DocumentItem> Items { get; set; } = new List<DocumentItem>();
    public ICollection<DocumentAccountDetail> AccountDetails { get; set; } = new List<DocumentAccountDetail>();
}
