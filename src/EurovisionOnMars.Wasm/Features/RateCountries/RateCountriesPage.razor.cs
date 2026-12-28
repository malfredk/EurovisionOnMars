using System.Net.Http.Json;
using EurovisionOnMars.Dto.Players.GetRatings;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace EurovisionOnMars.Wasm.Features.RateCountries;

public partial class RateCountriesPage
{
    [Parameter] public int PlayerId { get; set; }
    public List<PlayerRatingDto> PlayerRatings { get; set; } = new ();

    const string PODIUM_ICON = @"<svg style=""width:24px;height:24px"" viewBox=""0 0 640 512"">
        <path fill=""currentColor"" d=""M353.8 54.1L330.2 6.3c-3.9-8.3-16.1-8.6-20.4 0L286.2 54.1l-52.3 7.5c-9.3 1.4-13.3 12.9-6.4 19.8l38 37-9 52.1c-1.4 9.3 8.2 16.5 16.8 12.2l46.9-24.8 46.6 24.4c8.6 4.3 18.3-2.9 16.8-12.2l-9-52.1 38-36.6c6.8-6.8 2.9-18.3-6.4-19.8l-52.3-7.5zM256 256c-17.7 0-32 14.3-32 32V480c0 17.7 14.3 32 32 32H384c17.7 0 32-14.3 32-32V288c0-17.7-14.3-32-32-32H256zM32 320c-17.7 0-32 14.3-32 32V480c0 17.7 14.3 32 32 32H160c17.7 0 32-14.3 32-32V352c0-17.7-14.3-32-32-32H32zm416 96v64c0 17.7 14.3 32 32 32H608c17.7 0 32-14.3 32-32V416c0-17.7-14.3-32-32-32H480c-17.7 0-32 14.3-32 32z"" />
        </svg>";

    protected override async Task OnInitializedAsync()
    {
        await FetchRatings();
    }

    private async Task HandleSelectRating(TableRowClickEventArgs<PlayerRatingDto> tableRowClickEventArgs)
    {
        var selectedRating = tableRowClickEventArgs.Item;
        var parameters = new DialogParameters
        {
            [nameof(PointsDialog.PlayerId)] = PlayerId,
            [nameof(PointsDialog.Rating)] = selectedRating
        };

        var dialogResponse = await DialogService.ShowAsync<PointsDialog>($"{selectedRating.Country.Name}", parameters);
        var dialogResult = await dialogResponse.Result;
        if (!dialogResult.Canceled)
        {
            await FetchRatings();
            StateHasChanged();
        }
    }

    private async Task FetchRatings()
    {
        var response = await Http.GetAsync($"/api/players/{PlayerId}/ratings");
        if (response.IsSuccessStatusCode)
        {
            PlayerRatings = await response.Content.ReadFromJsonAsync<List<PlayerRatingDto>>();
            Console.WriteLine($"Got ratings for player with id={PlayerId}");
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine($"Failed to get ratings for player with id={PlayerId}");
        }
    }

    private int CalculateNumberOfSpecialPoints(PlayerRatingDto rating, int specialPoints)
    {
        return ConvertBoolToInt(HasGivenSpecialPoints(rating.Category1Points, specialPoints))
        + ConvertBoolToInt(HasGivenSpecialPoints(rating.Category2Points, specialPoints))
        + ConvertBoolToInt(HasGivenSpecialPoints(rating.Category3Points, specialPoints));
    }

    private int ConvertBoolToInt(bool boolValue)
    {
        return boolValue ? 1 : 0;
    }

    private bool HasGivenSpecialPoints(int? categoryPoints, int specialPoints)
    {
        return categoryPoints != null && categoryPoints == specialPoints;
    }

    private bool IsTied(PlayerRatingDto rating) 
    {
        var calculatedRank = rating.Prediction.CalculatedRank;
        if (calculatedRank == null)
        {
            return false;
        }

        var sameRankCount = PlayerRatings
            .Count(r => r.Prediction.CalculatedRank == calculatedRank);
        return sameRankCount > 1;
    }

    private async Task HandleTieBreak(PlayerRatingDto tiedRating)
    {
        var tiedRatings = PlayerRatings
            .Where(r => r.Prediction.CalculatedRank == tiedRating.Prediction.CalculatedRank)
            .ToList();

        var parameters = new DialogParameters
        {
            [nameof(TieBreakerDialog.PlayerId)] = PlayerId,
            [nameof(TieBreakerDialog.TiedRatings)] = tiedRatings
        };

        var options = new DialogOptions
        {
            Position = DialogPosition.TopCenter
        };

        var dialogResponse = await DialogService.ShowAsync<TieBreakerDialog>($"land på {tiedRating.Prediction.CalculatedRank}. plass", parameters, options);
        var dialogResult = await dialogResponse.Result;
        if (!dialogResult.Canceled)
        {
            await FetchRatings();
            StateHasChanged();
        }
    }
}
