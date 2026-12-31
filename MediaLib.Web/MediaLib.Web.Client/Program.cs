using MediaLib.Web.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<AuthenticationStateProvider>(
    sp => sp.GetRequiredService<SessionService>());
builder.Services.AddScoped(sp => new HttpClient(
    new AuthHandler(sp.GetRequiredService<SessionService>())
    {
        InnerHandler = new HttpClientHandler()
    })
{ BaseAddress = new Uri(SessionService.ApiUrl) });

await builder.Build().RunAsync();