using Axiom.Database.Auditing;
using Axiom.Shared.Extensions;

namespace Axiom.Identity.Services;

public class HttpContextAuditUserProvider : IAuditUserProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextAuditUserProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public long GetCurrentUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            return AuditDefaults.SystemUserId;
        }

        return user.GetUserIdAsLong() ?? AuditDefaults.SystemUserId;
    }
}
