namespace Axiom.Shared.Models;

public class PriceListItemDto : AuditableDto
{
    public long PriceListId { get; set; }
    public long ProductId { get; set; }
    public decimal Price { get; set; }
}
