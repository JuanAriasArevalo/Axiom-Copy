namespace Axiom.Database.Auditing;

public interface IAuditUserProvider
{
    long GetCurrentUserId();
}
