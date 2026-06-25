using Serilog.Context;

namespace Axiom.Api.Middleware;

public class SerilogEnrichmentMiddleware
{
    private readonly RequestDelegate _next;

    public SerilogEnrichmentMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var user = context.User?.Identity?.Name ?? "anonymous";
        var requestPath = context.Request.Path.Value ?? string.Empty;

        using (LogContext.PushProperty("OriginIP", ip))
        using (LogContext.PushProperty("LoggedUser", user))
        using (LogContext.PushProperty("Client", "API"))
        using (LogContext.PushProperty("RequestPath", requestPath))
        {
            await _next(context);
        }
    }
}
