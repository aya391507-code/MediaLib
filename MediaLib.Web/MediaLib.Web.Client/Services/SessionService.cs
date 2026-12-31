using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using MediaLib.Shared;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace MediaLib.Web.Client.Services;

public class SessionService(IJSRuntime js) : AuthenticationStateProvider
{
    public const string ApiUrl = "https://localhost:7192/";
    private const string Cle = "medialib.session";
    private readonly HttpClient http = new() { BaseAddress = new Uri(ApiUrl) };
    private readonly SemaphoreSlim verrou = new(1, 1);

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        string? jeton = null;
        try { jeton = await JetonAsync(); }
        catch (HttpRequestException) { } // API injoignable

        var identite = jeton is null
            ? new ClaimsIdentity()
            : new ClaimsIdentity(LireClaims(jeton), "jwt", "email", "role");
        return new AuthenticationState(new ClaimsPrincipal(identite));
    }

    // Retourne un access token valide, en le rafraîchissant si nécessaire
    public async Task<string?> JetonAsync()
    {
        await verrou.WaitAsync();
        try
        {
            var texte = await js.InvokeAsync<string?>("sessionStorage.getItem", Cle);
            if (texte is null) return null;

            var session = JsonSerializer.Deserialize<AuthReponse>(texte)!;
            if (session.Expiration > DateTime.UtcNow.AddSeconds(30))
                return session.AccessToken;

            var reponse = await http.PostAsJsonAsync("api/auth/refresh",
                new RefreshDto { RefreshToken = session.RefreshToken });
            if (reponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                await js.InvokeVoidAsync("sessionStorage.removeItem", Cle);
                Notifier();
                return null;
            }
            if (!reponse.IsSuccessStatusCode) return null;

            var nouvelle = await reponse.Content.ReadFromJsonAsync<AuthReponse>();
            await EnregistrerAsync(nouvelle!);
            return nouvelle!.AccessToken;
        }
        finally { verrou.Release(); }
    }

    public async Task<string?> ConnecterAsync(ConnexionDto dto)
    {
        var reponse = await http.PostAsJsonAsync("api/auth/connexion", dto);
        if (reponse.StatusCode == HttpStatusCode.TooManyRequests)
            return "Trop de tentatives. Réessayez dans une minute.";
        if (!reponse.IsSuccessStatusCode)
            return "E-mail ou mot de passe incorrect.";

        await EnregistrerAsync((await reponse.Content.ReadFromJsonAsync<AuthReponse>())!);
        Notifier();
        return null;
    }

    public async Task<string?> InscrireAsync(InscriptionDto dto)
    {
        var reponse = await http.PostAsJsonAsync("api/auth/inscription", dto);
        if (reponse.IsSuccessStatusCode) return null;
        return reponse.StatusCode == HttpStatusCode.Conflict
            ? "Cet e-mail est déjà utilisé."
            : "Inscription refusée. Le mot de passe doit avoir 8 caractères, "
              + "une majuscule, une minuscule et un chiffre.";
    }

    public async Task DeconnecterAsync()
    {
        var texte = await js.InvokeAsync<string?>("sessionStorage.getItem", Cle);
        await js.InvokeVoidAsync("sessionStorage.removeItem", Cle);
        Notifier();
        if (texte is null) return;

        var session = JsonSerializer.Deserialize<AuthReponse>(texte)!;
        await http.PostAsJsonAsync("api/auth/deconnexion",
            new RefreshDto { RefreshToken = session.RefreshToken });
    }

    private ValueTask EnregistrerAsync(AuthReponse session) =>
        js.InvokeVoidAsync("sessionStorage.setItem", Cle, JsonSerializer.Serialize(session));

    private void Notifier() =>
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    private static IEnumerable<Claim> LireClaims(string jwt)
    {
        var charge = jwt.Split('.')[1].Replace('-', '+').Replace('_', '/');
        charge = charge.PadRight(charge.Length + (4 - charge.Length % 4) % 4, '=');
        using var json = JsonDocument.Parse(Convert.FromBase64String(charge));

        var claims = new List<Claim>();
        foreach (var p in json.RootElement.EnumerateObject())
        {
            if (p.Value.ValueKind == JsonValueKind.Array)
                claims.AddRange(p.Value.EnumerateArray()
                    .Select(v => new Claim(p.Name, v.ToString())));
            else
                claims.Add(new Claim(p.Name, p.Value.ToString()));
        }
        return claims;
    }
}