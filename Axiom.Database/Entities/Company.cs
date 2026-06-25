namespace Axiom.Database.Entities;

public class Company : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long CountryId { get; set; }
    public long BaseCurrencyId { get; set; }
    public long? DefaultPriceListId { get; set; }

    public Country? Country { get; set; }
    public Currency? BaseCurrency { get; set; }
    public PriceList? DefaultPriceList { get; set; }
    public ICollection<AccountingAccount> Accounts { get; set; } = [];
    public ICollection<AccountingPeriod> Periods { get; set; } = [];
    public ICollection<JournalEntry> JournalEntries { get; set; } = [];
    public ICollection<Client> Clients { get; set; } = [];
    public ICollection<Vendor> Vendors { get; set; } = [];
    public ICollection<Warehouse> Warehouses { get; set; } = [];
    public ICollection<PriceList> PriceLists { get; set; } = [];
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<DocumentType> DocumentTypes { get; set; } = [];
    public ICollection<Document> Documents { get; set; } = [];
    public ICollection<UserCompanyRole> UserRoles { get; set; } = [];
}
