namespace Axiom.Database.Entities;

public class Country : BaseEntity
{
    public string Code2 { get; set; } = string.Empty;
    
    public string Code3 { get; set; } = string.Empty;
    
    public string Name { get; set; } = string.Empty;
    
    public string OfficialName { get; set; } = string.Empty;
    
    public long DefaultCurrencyId { get; set; }

    public Currency? DefaultCurrency { get; set; }
    public ICollection<Company> Companies { get; set; } = new List<Company>();
}
