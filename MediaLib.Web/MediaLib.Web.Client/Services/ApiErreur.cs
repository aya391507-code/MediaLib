using System.Net.Http.Json;
using System.Text.Json;

namespace MediaLib.Web.Client.Services;

public static class ApiErreur
{
    public static async Task<string> MessageAsync(this HttpResponseMessage reponse, string succes)
    {
        if (reponse.IsSuccessStatusCode) return succes;
        try
        {
            var json = await reponse.Content.ReadFromJsonAsync<JsonElement>();
            return json.GetProperty("title").GetString()!;
        }
        catch { return $"Erreur {(int)reponse.StatusCode}."; }
    }
}