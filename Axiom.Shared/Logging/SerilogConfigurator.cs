using System.Collections.ObjectModel;
using System.Data;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;

namespace Axiom.Shared.Logging;

public static class SerilogConfigurator
{
    private const string AspNetCoreSourcePrefix = "Microsoft.AspNetCore.";
    private const string LogsEndpointPath = "/api/logs";
    private const string LogsEndpointAction = "LogsController.PostLog";

    public static ColumnOptions GetColumnOptions()
    {
        var options = new ColumnOptions();
        options.AdditionalColumns = new Collection<SqlColumn>
        {
            new SqlColumn { ColumnName = "OriginIP", DataType = SqlDbType.NVarChar, DataLength = 50 },
            new SqlColumn { ColumnName = "LoggedUser", DataType = SqlDbType.NVarChar, DataLength = 256 },
            new SqlColumn { ColumnName = "Client", DataType = SqlDbType.NVarChar, DataLength = 50 }
        };
        return options;
    }

    public static bool IsLoggingEndpointFrameworkEvent(LogEvent logEvent)
    {
        if (HasRequestPathContaining(logEvent, LogsEndpointPath))
        {
            return true;
        }

        if (!HasSourceContextPrefix(logEvent, AspNetCoreSourcePrefix))
        {
            return false;
        }

        return HasPropertyContaining(logEvent, "EndpointName", LogsEndpointAction)
            || HasPropertyContaining(logEvent, "ActionName", LogsEndpointAction);
    }

    private static bool HasSourceContextPrefix(LogEvent logEvent, string sourcePrefix)
    {
        return TryGetPropertyValue(logEvent, "SourceContext", out var sourceContext)
            && sourceContext.StartsWith(sourcePrefix, StringComparison.Ordinal);
    }

    private static bool HasPropertyContaining(LogEvent logEvent, string propertyName, string value)
    {
        return TryGetPropertyValue(logEvent, propertyName, out var propertyValue)
            && propertyValue.Contains(value, StringComparison.Ordinal);
    }

    private static bool HasRequestPathContaining(LogEvent logEvent, string path)
    {
        return TryGetPropertyValue(logEvent, "RequestPath", out var requestPath)
            && requestPath.Contains(path, StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryGetPropertyValue(LogEvent logEvent, string propertyName, out string value)
    {
        value = string.Empty;

        if (!logEvent.Properties.TryGetValue(propertyName, out var propertyValue))
        {
            return false;
        }

        value = propertyValue is ScalarValue scalarValue
            ? scalarValue.Value?.ToString() ?? string.Empty
            : propertyValue.ToString();

        return true;
    }
}
