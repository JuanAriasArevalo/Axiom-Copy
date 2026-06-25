namespace Axiom.Database.Entities;

public class UserCompanyRole : BaseEntity
{
    public long UserId { get; set; }
    public long CompanyId { get; set; }
    public string RoleName { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }
    public Company? Company { get; set; }
}
