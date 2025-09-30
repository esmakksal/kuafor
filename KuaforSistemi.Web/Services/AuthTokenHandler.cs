using System.Net.Http.Headers;

namespace KuaforSistemi.Web.Services;

public class AuthTokenHandler : DelegatingHandler
{
    private readonly IAuthStateService _authStateService;

    public AuthTokenHandler(IAuthStateService authStateService)
    {
        _authStateService = authStateService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _authStateService.GetTokenAsync();
        
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        // 401 Unauthorized durumunda logout yap
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await _authStateService.LogoutAsync();
        }

        return response;
    }
}
