namespace Axiom.Database.Entities;

public class Client : BaseEntity
{
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long AccountId { get; set; }

    public Company? Company { get; set; }
    public AccountingAccount? Account { get; set; }
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
