using System.Net.Http.Json;
using EurovisionOnMars.Dto.Players.GetRatingGameResults;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace EurovisionOnMars.Wasm.Features.PlayerGameResult;

public partial class PlayerGameResultPage
{
    [Parameter] public int PlayerId { get; set; }
    public List<RatingGameResultDto> RatingGameResults { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var response = await Http.GetAsync($"/api/players/{PlayerId}/rating-results");
        if (response.IsSuccessStatusCode)
        {
            RatingGameResults = await response.Content.ReadFromJsonAsync<List<RatingGameResultDto>>();
            RatingGameResults = RatingGameResults.OrderBy(r => r.Country.ActualRank).ToList();
            Console.WriteLine($"Got rating results for player with id={PlayerId}");
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine($"Failed to get rating results for player with id={PlayerId}");
        }
    }

    private int? GetAbsoluteRankDifference(RatingGameResultDto ratingGameResult)
    {
        var rankDifference = ratingGameResult.RankDifference;
        if (rankDifference is null)
        {
            return null;
        }
        return Math.Abs((int)ratingGameResult.RankDifference!);
    }

    private ArrowDirection GetArrowDirection(RatingGameResultDto ratingGameResult)
    {
        var rankDifference = ratingGameResult.RankDifference!;
        if (rankDifference is null || 
            rankDifference == 0 ||
            rankDifference == 26)
        {
            return ArrowDirection.NONE;
        }
        else if (rankDifference > 0)
        {
            return ArrowDirection.DOWN;
        }
        else
        {
            return ArrowDirection.UP;
        }
    }

    enum ArrowDirection
    {
        UP,
        DOWN,
        NONE
    }
}
