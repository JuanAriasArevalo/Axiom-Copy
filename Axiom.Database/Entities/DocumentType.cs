using Axiom.Database.Enums;

namespace Axiom.Database.Entities;

public class DocumentType : BaseEntity
{
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long CounterAccountId { get; set; }
    public long CurrencyId { get; set; }

    public Company? Company { get; set; }
    public AccountingAccount? CounterAccount { get; set; }
    public Currency? Currency { get; set; }
    public ICollection<DocumentTypeModuleEffect> ModuleEffects { get; set; } = new List<DocumentTypeModuleEffect>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
