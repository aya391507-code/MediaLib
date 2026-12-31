using System.Net.Http.Headers;

namespace MediaLib.Web.Client.Services;

public class AuthHandler(SessionService session) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var jeton = await session.JetonAsync();
        if (jeton is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jeton);
        return await base.SendAsync(request, cancellationToken);
    }
}