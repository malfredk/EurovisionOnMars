using System.Net.Http.Json;

namespace EurovisionOnMars.Wasm.Features.JoinGame;

internal sealed class JoinGameApi(HttpClient http)
{
    public Task<HttpResponseMessage> CreatePlayerAsync(string username) =>
        http.PostAsJsonAsync("/api/players/", username);

    public Task<HttpResponseMessage> FindPlayerAsync(string username) =>
        http.GetAsync($"/api/players/{username}");
}
