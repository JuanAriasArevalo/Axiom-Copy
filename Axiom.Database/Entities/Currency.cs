namespace Axiom.Database.Entities;

public class Currency : BaseEntity
{
    public string Code2 { get; set; } = string.Empty;
    public string Code3 { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public int DecimalPlaces { get; set; } = 2;

    public ICollection<Country> CountriesWithDefaultCurrency { get; set; } = new List<Country>();
    public ICollection<Company> CompaniesWithBaseCurrency { get; set; } = new List<Company>();
    public ICollection<DocumentType> DocumentTypes { get; set; } = new List<DocumentType>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<PriceList> PriceLists { get; set; } = new List<PriceList>();
}