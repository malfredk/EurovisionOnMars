using System.Net.Http.Json;
using EurovisionOnMars.Dto.Players.RateCountry;
using EurovisionOnMars.Dto.Players.ResolveTieBreak;

namespace EurovisionOnMars.Wasm.Features.PlayerRatings;

internal sealed class PlayerRatingsApi(HttpClient http)
{
    public Task<HttpResponseMessage> GetRatingsAsync(int playerId) =>
        http.GetAsync($"/api/players/{playerId}/ratings");

    public Task<HttpResponseMessage> UpdateRatingAsync(int playerId, int ratingId, RateCountryRequestDto request) =>
        http.PatchAsJsonAsync($"/api/players/{playerId}/ratings/{ratingId}/", request);

    public Task<HttpResponseMessage> ResolveTieBreakAsync(int playerId, ResolveTieBreakRequestDto request) =>
        http.PatchAsJsonAsync($"/api/players/{playerId}/predictions/tie-break", request);
}
