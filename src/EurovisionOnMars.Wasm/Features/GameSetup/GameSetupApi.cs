using System.Net.Http.Json;
using EurovisionOnMars.Dto.Countries;

namespace EurovisionOnMars.Wasm.Features.GameSetup;

internal sealed class GameSetupApi(HttpClient http)
{
    public Task<HttpResponseMessage> UpdateRankAsync(int countryId, int rank) =>
        http.PatchAsJsonAsync($"/api/countries/{countryId}/rank", rank);

    public Task<HttpResponseMessage> GetCountriesAsync() =>
        http.GetAsync("/api/countries");

    public Task<HttpResponseMessage> CalculateResultsAsync() =>
        http.PostAsync("/api/game-results/calculate", null);

    public Task<HttpResponseMessage> CreateCountryAsync(NewCountryRequestDto request) =>
        http.PostAsJsonAsync("/api/countries/", request);
}
