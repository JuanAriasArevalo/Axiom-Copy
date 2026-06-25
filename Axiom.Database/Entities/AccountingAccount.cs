namespace Axiom.Database.Entities;

public class AccountingAccount : BaseEntity
{
    public long CompanyId { get; set; }
    public long? ParentAccountId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;    
    public string NormalBalance { get; set; } = string.Empty;
    public bool IsPostingAccount { get; set; }
    public bool IsActive { get; set; } = true;

    public Company? Company { get; set; }
    public AccountingAccount? ParentAccount { get; set; }
    public ICollection<AccountingAccount> SubAccounts { get; set; } = [];
    public ICollection<JournalEntryLine> JournalEntries { get; set; } = [];
    public ICollection<AccountPeriodBalance> PeriodBalances { get; set; } = [];
    public ICollection<DocumentType> CounterDocumentTypes { get; set; } = [];
    public ICollection<Client> Clients { get; set; } = [];
    public ICollection<Vendor> Vendors { get; set; } = [];
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<DocumentAccountDetail> DocumentAccountDetails { get; set; } = [];
}
