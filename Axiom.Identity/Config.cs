using Duende.IdentityServer.Models;
using Microsoft.Extensions.Configuration;

namespace Axiom.Identity;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email(),
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            new ApiScope("axiom_api.full_access", "Full access to Axiom API")
        };

    public static IEnumerable<ApiResource> ApiResources =>
        new ApiResource[]
        {
            new ApiResource("axiom_api", "Axiom API")
            {
                Scopes = { "axiom_api.full_access" }
            }
        };

    public static IEnumerable<Client> GetClients(IConfiguration configuration)
    {
        var webRedirectUri = GetRequiredRedirectUri(configuration, "IdentityServer:Clients:Web:RedirectUri", RedirectClientType.Web);
        var webPostLogoutRedirectUri = GetRequiredRedirectUri(configuration, "IdentityServer:Clients:Web:PostLogoutRedirectUri", RedirectClientType.Web);
        var webCorsOrigin = GetRequiredOrigin(configuration, "IdentityServer:Clients:Web:AllowedCorsOrigin");
        var appRedirectUri = GetRequiredRedirectUri(configuration, "IdentityServer:Clients:App:RedirectUri", RedirectClientType.Native);
        var appPostLogoutRedirectUri = GetRequiredRedirectUri(configuration, "IdentityServer:Clients:App:PostLogoutRedirectUri", RedirectClientType.Native);

        return
        new Client[]
        {
            // Blazor WASM Client
            new Client
            {
                ClientId = "axiom_web",
                ClientName = "Axiom Web Client",
                AllowedGrantTypes = GrantTypes.Code,
                RequireClientSecret = false,
                RequirePkce = true,

                RedirectUris = { webRedirectUri },
                PostLogoutRedirectUris = { webPostLogoutRedirectUri },
                AllowedCorsOrigins = { webCorsOrigin },

                AllowedScopes = { "openid", "profile", "email", "axiom_api.full_access" }
            },
            // WPF Client
            new Client
            {
                ClientId = "axiom_app",
                ClientName = "Axiom WPF Client",
                AllowedGrantTypes = GrantTypes.Code,
                RequireClientSecret = false,
                RequirePkce = true,

                RedirectUris = { appRedirectUri },
                PostLogoutRedirectUris = { appPostLogoutRedirectUri },

                AllowedScopes = { "openid", "profile", "email", "axiom_api.full_access" }
            }
        };
    }

    private static string GetRequiredRedirectUri(
        IConfiguration configuration,
        string key,
        RedirectClientType clientType)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Redirect URI '{key}' is not configured.");
        }

        if (value.Contains('*', StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Redirect URI '{key}' must not contain wildcards.");
        }

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException($"Redirect URI '{key}' must be an absolute URI.");
        }

        if (!string.IsNullOrEmpty(uri.Fragment))
        {
            throw new InvalidOperationException($"Redirect URI '{key}' must not include a fragment.");
        }

        if (clientType == RedirectClientType.Web && uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException($"Web redirect URI '{key}' must use HTTPS.");
        }

        if (clientType == RedirectClientType.Native
            && (uri.Scheme != Uri.UriSchemeHttp || !uri.IsLoopback))
        {
            throw new InvalidOperationException($"Native redirect URI '{key}' must use HTTP loopback.");
        }

        return uri.AbsoluteUri;
    }

    private static string GetRequiredOrigin(IConfiguration configuration, string key)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"CORS origin '{key}' is not configured.");
        }

        if (value.Contains('*', StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"CORS origin '{key}' must not contain wildcards.");
        }

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException($"CORS origin '{key}' must be an absolute URI.");
        }

        if (uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException($"CORS origin '{key}' must use HTTPS.");
        }

        if (!string.IsNullOrEmpty(uri.AbsolutePath) && uri.AbsolutePath != "/")
        {
            throw new InvalidOperationException($"CORS origin '{key}' must not include a path.");
        }

        return uri.GetLeftPart(UriPartial.Authority);
    }

    private enum RedirectClientType
    {
        Web,
        Native
    }
}
