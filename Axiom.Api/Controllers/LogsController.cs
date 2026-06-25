using System.Security.Claims;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using Serilog.Context;
using Serilog.Events;

namespace Axiom.Api.Controllers;

[Authorize]
[ApiController]
[EnableRateLimiting("LogsPolicy")]
[Route("api/[controller]")]
public class LogsController : ControllerBase
{
    [HttpPost]
    [RequestSizeLimit(16 * 1024)]
    public IActionResult PostLog([FromBody] LogRequestDto request)
    {
        if (!TryResolveLevel(request.Level, out var level))
        {
            return BadRequest("Invalid log level.");
        }

        var user = User.Identity?.Name ?? "anonymous";
        var client = ResolveClient(request.Client);
        var message = NormalizeLogMessage(request.Message);

        using (LogContext.PushProperty("OriginIP", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"))
        using (LogContext.PushProperty("LoggedUser", user))
        using (LogContext.PushProperty("Client", client))
        {
            Log.Write(level, "{ClientLogMessage}", message);
        }

        return Ok();
    }

    private static bool TryResolveLevel(string? level, out LogEventLevel resolvedLevel)
    {
        resolvedLevel = LogEventLevel.Information;

        if (string.IsNullOrWhiteSpace(level))
        {
            return true;
        }

        return Enum.TryParse(level, ignoreCase: true, out resolvedLevel)
            && resolvedLevel is LogEventLevel.Information or LogEventLevel.Warning or LogEventLevel.Error;
    }

    private string ResolveClient(string? requestedClient)
    {
        var client = User.FindFirstValue("client_id")
            ?? User.FindFirstValue("azp")
            ?? requestedClient
            ?? "UnknownClient";

        return NormalizeLogMessage(client);
    }

    private static string NormalizeLogMessage(string message)
    {
        return message
            .Replace("\0", "\\0")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n");
    }
}

