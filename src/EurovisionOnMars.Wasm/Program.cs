using EurovisionOnMars.Wasm;
using EurovisionOnMars.Wasm.Features.GameSetup;
using EurovisionOnMars.Wasm.Features.JoinGame;
using EurovisionOnMars.Wasm.Features.PlayerRatings;
using EurovisionOnMars.Wasm.Features.Results;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient {
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) 
});
builder.Services.AddScoped<GameSetupApi>();
builder.Services.AddScoped<JoinGameApi>();
builder.Services.AddScoped<PlayerRatingsApi>();
builder.Services.AddScoped<ResultsApi>();
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.ClearAfterNavigation = false;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.MaxDisplayedSnackbars = 3;
    config.SnackbarConfiguration.VisibleStateDuration = 2500;
});

await builder.Build().RunAsync();
