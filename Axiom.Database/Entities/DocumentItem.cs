namespace Axiom.Database.Entities;

public class DocumentItem : BaseEntity
{
    public long DocumentId { get; set; }
    public long ProductId { get; set; }
    public long WarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }

    public Document? Document { get; set; }
    public Product? Product { get; set; }
    public Warehouse? Warehouse { get; set; }
}
