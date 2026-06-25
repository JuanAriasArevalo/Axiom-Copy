namespace Axiom.Database.Entities;

public class Product : BaseEntity
{
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsService { get; set; }
    public long AccountId { get; set; }

    public Company? Company { get; set; }
    public AccountingAccount? Account { get; set; }
    public ICollection<PriceListItem> PriceListItems { get; set; } = new List<PriceListItem>();
    public ICollection<ProductStandardCost> StandardCosts { get; set; } = new List<ProductStandardCost>();
    public ICollection<DocumentItem> DocumentItems { get; set; } = new List<DocumentItem>();
}
