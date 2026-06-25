namespace Axiom.Database.Entities;

public class Warehouse : BaseEntity
{
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public Company? Company { get; set; }
    public ICollection<ProductStandardCost> ProductStandardCosts { get; set; } = new List<ProductStandardCost>();
    public ICollection<DocumentItem> DocumentItems { get; set; } = new List<DocumentItem>();
}
