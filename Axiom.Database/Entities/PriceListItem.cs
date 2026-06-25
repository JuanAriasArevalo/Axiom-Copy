namespace Axiom.Database.Entities;

public class PriceListItem : BaseEntity
{
    public long PriceListId { get; set; }
    public long ProductId { get; set; }
    public decimal Price { get; set; }

    public PriceList? PriceList { get; set; }
    public Product? Product { get; set; }
}
