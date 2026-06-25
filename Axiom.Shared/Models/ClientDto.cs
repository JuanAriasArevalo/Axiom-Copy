namespace Axiom.Shared.Models;

public class ClientDto : AuditableDto
{
    public long CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long AccountId { get; set; }
}
