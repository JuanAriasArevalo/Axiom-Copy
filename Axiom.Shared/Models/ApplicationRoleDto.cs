namespace Axiom.Shared.Models;

public class ApplicationRoleDto : AuditableDto
{
    public string? Name { get; set; }
    public string? NormalizedName { get; set; }
    public string? ConcurrencyStamp { get; set; }
}
