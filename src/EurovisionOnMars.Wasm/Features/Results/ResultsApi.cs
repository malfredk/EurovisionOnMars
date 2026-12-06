namespace EurovisionOnMars.Wasm.Features.Results;

internal sealed class ResultsApi(HttpClient http)
{
    public Task<HttpResponseMessage> GetStandingsAsync() =>
        http.GetAsync("/api/game-results");

    public Task<HttpResponseMessage> GetRatingResultsAsync(int playerId) =>
        http.GetAsync($"/api/players/{playerId}/rating-results");
}
