using IdentityModel.OidcClient;
using IdentityModel.OidcClient.Browser;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace Axiom.App.Services;

public class AuthService
{
    private readonly OidcClient _oidcClient;
    public string? AccessToken { get; private set; }

    public AuthService(IConfiguration configuration)
    {
        var redirectUri = GetRequiredLoopbackUri(configuration, "Identity:RedirectUri");
        var postLogoutRedirectUri = GetRequiredLoopbackUri(configuration, "Identity:PostLogoutRedirectUri");

        var options = new OidcClientOptions
        {
            Authority = GetRequiredHttpsUri(configuration, "Identity:Authority"),
            ClientId = GetRequiredValue(configuration, "Identity:ClientId"),
            RedirectUri = redirectUri.AbsoluteUri,
            PostLogoutRedirectUri = postLogoutRedirectUri.AbsoluteUri,
            Scope = configuration["Identity:Scope"] ?? "openid profile email axiom_api.full_access",
            Browser = new SystemBrowser(redirectUri, postLogoutRedirectUri)
        };

        _oidcClient = new OidcClient(options);
    }

    public async Task<bool> LoginAsync()
    {
        var result = await _oidcClient.LoginAsync(new LoginRequest());
        if (result.IsError)
        {
            return false;
        }

        AccessToken = result.AccessToken;
        return true;
    }

    public async Task LogoutAsync()
    {
        await _oidcClient.LogoutAsync(new LogoutRequest());
        AccessToken = null;
    }

    private static string GetRequiredValue(IConfiguration configuration, string key)
    {
        return configuration[key]
            ?? throw new InvalidOperationException($"Configuration value '{key}' is not configured.");
    }

    private static string GetRequiredHttpsUri(IConfiguration configuration, string key)
    {
        var value = GetRequiredValue(configuration, key);
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException($"Configuration value '{key}' must be an absolute HTTPS URI.");
        }

        return uri.AbsoluteUri.TrimEnd('/');
    }

    private static Uri GetRequiredLoopbackUri(IConfiguration configuration, string key)
    {
        var value = GetRequiredValue(configuration, key);
        if (value.Contains('*', StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Redirect URI '{key}' must not contain wildcards.");
        }

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttp
            || !uri.IsLoopback
            || !string.IsNullOrEmpty(uri.Fragment))
        {
            throw new InvalidOperationException($"Redirect URI '{key}' must be an absolute HTTP loopback URI without a fragment.");
        }

        return uri;
    }
}

public class SystemBrowser : IBrowser
{
    private readonly int _port;
    private readonly HashSet<string> _allowedPaths;

    public SystemBrowser(params Uri[] redirectUris)
    {
        if (redirectUris.Length == 0)
        {
            throw new ArgumentException("At least one redirect URI is required.", nameof(redirectUris));
        }

        _port = redirectUris[0].Port;
        if (redirectUris.Any(uri => uri.Port != _port || !uri.IsLoopback || uri.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidOperationException("All native redirect URIs must use the same HTTP loopback port.");
        }

        _allowedPaths = redirectUris
            .Select(uri => uri.AbsolutePath)
            .ToHashSet(StringComparer.Ordinal);
    }

    public async Task<BrowserResult> InvokeAsync(BrowserOptions options, CancellationToken cancellationToken = default)
    {
        using var listener = new HttpListener();
        foreach (var path in _allowedPaths)
        {
            listener.Prefixes.Add($"http://localhost:{_port}{path}");
        }

        listener.Start();

        OpenBrowser(options.StartUrl);

        try
        {
            var context = await listener.GetContextAsync();
            var response = context.Response;

            if (context.Request.Url is null || !_allowedPaths.Contains(context.Request.Url.AbsolutePath))
            {
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Close();
                return new BrowserResult
                {
                    ResultType = BrowserResultType.UnknownError,
                    Error = "Unexpected redirect URI path."
                };
            }

            var responseString = "<html><body><h1>You can now return to the application.</h1></body></html>";
            var buffer = Encoding.UTF8.GetBytes(responseString);
            response.ContentLength64 = buffer.Length;
            await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            response.OutputStream.Close();

            return new BrowserResult
            {
                Response = context.Request.Url?.OriginalString,
                ResultType = BrowserResultType.Success
            };
        }
        catch (Exception ex)
        {
            return new BrowserResult
            {
                ResultType = BrowserResultType.UnknownError,
                Error = ex.Message
            };
        }
        finally
        {
            listener.Stop();
        }
    }

    private void OpenBrowser(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Process.Start(new ProcessStartInfo("cmd", $"/c start \"\" \"{url}\"") { CreateNoWindow = true });
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Process.Start("xdg-open", url);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                Process.Start("open", url);
            }
            else
            {
                throw;
            }
        }
    }
}
