namespace Axiom.Shared.Models;

public class AccountingAccountDto : AuditableDto, ICompanyScopedDto
{
    public long CompanyId { get; set; }
    public long? ParentAccountId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;    
    public string NormalBalance { get; set; } = string.Empty;
    public bool IsPostingAccount { get; set; }
    public bool IsActive { get; set; } = true;
}
