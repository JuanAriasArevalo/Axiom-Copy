using System.Net.Http;
using System.Net.Http.Headers;

namespace Axiom.App.Services;

public class TokenHandler : DelegatingHandler
{
    private readonly AuthService _authService;

    public TokenHandler(AuthService authService)
    {
        _authService = authService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(_authService.AccessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _authService.AccessToken);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
