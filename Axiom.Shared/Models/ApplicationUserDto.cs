namespace Axiom.Shared.Models;

public class ApplicationUserDto : AuditableDto
{
    public string? UserName { get; set; }
    public string? NormalizedUserName { get; set; }
    public string? Email { get; set; }
    public string? NormalizedEmail { get; set; }
    public bool EmailConfirmed { get; set; }
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool LockoutEnabled { get; set; }
    public int AccessFailedCount { get; set; }
    public string? FullName { get; set; }
    public long DefaultCompanyId { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string? ConcurrencyStamp { get; set; }
}
