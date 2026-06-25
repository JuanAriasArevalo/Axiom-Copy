namespace Axiom.Database.Entities;

public class PriceList : BaseEntity
{
    public long CompanyId { get; set; }
    public long CurrencyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public bool IsDefault { get; set; }

    public Company? Company { get; set; }
    public Currency? Currency { get; set; }
    public ICollection<PriceListItem> Items { get; set; } = new List<PriceListItem>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
