using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

namespace RxLink.Mvc.ApiClient.Auth;

public sealed class AuthTokenHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IAuthApiClient _authApiClient;

    public AuthTokenHandler(IHttpContextAccessor httpContextAccessor, IAuthApiClient authApiClient)
    {
        _httpContextAccessor = httpContextAccessor;
        _authApiClient = authApiClient;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        string? accessToken = httpContext?.User.FindFirst(RxLinkClaimTypes.AccessToken)?.Value;

        if (accessToken is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized || httpContext is null)
        {
            return response;
        }

        string? refreshToken = httpContext.User.FindFirst(RxLinkClaimTypes.RefreshToken)?.Value;
        if (refreshToken is null)
        {
            return response;
        }

        LoginResponse refreshed;
        try
        {
            refreshed = await _authApiClient.RefreshAsync(refreshToken, cancellationToken);
        }
        catch (ApiClientException)
        {
            await httpContext.SignOutAsync(RxLinkAuthConstants.CookieScheme);
            return response;
        }

        await httpContext.SignInAsync(RxLinkAuthConstants.CookieScheme, AuthClaimsFactory.CreatePrincipal(refreshed));

        response.Dispose();
        using var retryRequest = await CloneAsync(request);
        retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", refreshed.AccessToken);
        return await base.SendAsync(retryRequest, cancellationToken);
    }

    private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage original)
    {
        var clone = new HttpRequestMessage(original.Method, original.RequestUri);

        if (original.Content is not null)
        {
            var buffer = new MemoryStream();
            await original.Content.CopyToAsync(buffer);
            buffer.Position = 0;
            clone.Content = new StreamContent(buffer);
            foreach (var header in original.Content.Headers)
            {
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        foreach (var header in original.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return clone;
    }
}
