using Axiom.Database.Auditing;
using Microsoft.AspNetCore.Identity;

namespace Axiom.Database.Entities;

public class ApplicationUser : IdentityUser<long>, IAuditableEntity
{
    public string? FullName { get; set; }
    public long DefaultCompanyId { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public ICollection<UserCompanyRole> CompanyRoles { get; set; } = (List<UserCompanyRole>)[];
    public DateTime CreatedAt { get; set; }
    public long CreatedById { get; set; } = AuditDefaults.SystemUserId;
    public DateTime? ModifiedAt { get; set; }
    public long? ModifiedById { get; set; }
}

public class ApplicationRole : IdentityRole<long>, IAuditableEntity
{
    public ApplicationRole() : base() { }
    public ApplicationRole(string roleName) : base(roleName) { }
    public DateTime CreatedAt { get; set; }
    public long CreatedById { get; set; } = AuditDefaults.SystemUserId;
    public DateTime? ModifiedAt { get; set; }
    public long? ModifiedById { get; set; }
}
