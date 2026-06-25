namespace Axiom.Database.Entities;

public class DocumentAccountDetail : BaseEntity
{
    public long DocumentId { get; set; }
    public long AccountId { get; set; }
    public decimal Amount { get; set; }

    public Document? Document { get; set; }
    public AccountingAccount? Account { get; set; }
}
