namespace Axiom.Database.Entities;

public class ProductStandardCost : BaseEntity
{
    public long CompanyId { get; set; }
    public long WarehouseId { get; set; }
    public long ProductId { get; set; }
    public decimal StandardCost { get; set; }

    public Company? Company { get; set; }
    public Warehouse? Warehouse { get; set; }
    public Product? Product { get; set; }
}
