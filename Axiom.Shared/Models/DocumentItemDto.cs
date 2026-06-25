namespace Axiom.Shared.Models;

public class DocumentItemDto : AuditableDto
{
    public long DocumentId { get; set; }
    public long ProductId { get; set; }
    public long WarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }
}
