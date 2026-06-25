namespace Axiom.Shared.Models;

public class ProductStandardCostDto : AuditableDto
{
    public long CompanyId { get; set; }
    public long WarehouseId { get; set; }
    public long ProductId { get; set; }
    public decimal StandardCost { get; set; }
}
