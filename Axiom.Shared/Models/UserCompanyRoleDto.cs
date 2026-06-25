namespace Axiom.Shared.Models;

public class UserCompanyRoleDto : AuditableDto
{
    public long UserId { get; set; }
    public long CompanyId { get; set; }
    public string RoleName { get; set; } = string.Empty;
}
