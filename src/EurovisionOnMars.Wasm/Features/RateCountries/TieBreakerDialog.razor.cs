using System.Net.Http.Json;
using EurovisionOnMars.Dto.Players.GetRatings;
using EurovisionOnMars.Dto.Players.ResolveTieBreak;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using MudBlazor.Utilities;

namespace EurovisionOnMars.Wasm.Features.RateCountries;

public partial class TieBreakerDialog
{
    [CascadingParameter] public IMudDialogInstance Dialog { get; set; } = default!;
    
    [Parameter] public int PlayerId { get; set; }
    [Parameter] public List<PlayerRatingDto> TiedRatings { get; set; } = new();

    private const string ZONE_ID = "TieBreakerZone";

    private int _calculatedRank;
    private List<TieRating> _orderedRatings = new();
    private bool _tieBreakAlreadyResolved;
    private bool _userReordered;

    private sealed class TieRating
    {
        public int PredictionId { get; init; }
        public int Order { get; set; }
        public required string CountryName { get; init; }
        public string Zone { get; set; } = ZONE_ID;
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();

        _calculatedRank = (int)TiedRatings.FirstOrDefault()!.Prediction!.CalculatedRank!;

        _orderedRatings = TiedRatings
            .OrderBy(r => r.Prediction.TieBreakDemotion ?? 0)
            .Select((r, index) => new TieRating
            {
                PredictionId = r.Prediction!.Id,
                Order = index,
                CountryName = r.Country.Name,
            })
            .ToList();

        _tieBreakAlreadyResolved = TiedRatings.Any(r => r.Prediction?.TieBreakDemotion is not null);
    }

    private void OnItemDropped(MudItemDropInfo<TieRating> dropInfo)
    {
        dropInfo.Item.Zone = dropInfo.DropzoneIdentifier;
        _orderedRatings.UpdateOrder(dropInfo, r => r.Order);

        _orderedRatings = _orderedRatings
            .OrderBy(r => r.Order)
            .ToList();

        _userReordered = true;

        StateHasChanged();
    }

    private void Cancel()
    {
        Dialog.Cancel();
    }

    private async Task SavePredictions()
    {
        var request = CreateRequest();
        if (request is null)
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            return;
        }

        var response = await Http.PatchAsJsonAsync($"/api/players/{PlayerId}/predictions/tie-break", request);
        
        if (response.IsSuccessStatusCode)
        {
            Snackbar.Add("rangering lagret", Severity.Success);
            Dialog.Close();
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            Snackbar.Add("stemming er stengt", Severity.Error);
            Console.WriteLine($"Failed to update predictions due to: {response.StatusCode}");
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine($"Failed to update predictions due to: {response.StatusCode}");
        }
    }

    private ResolveTieBreakRequestDto? CreateRequest()
    {
        if (_orderedRatings.Count == 0)
        {
            Console.WriteLine("Ordered ratings is empty.");
            return null;
        }

        var orderedPredictionIds = _orderedRatings
            .OrderBy(r => r.Order)
            .Select(r => r.PredictionId)
            .ToList();

        return new ResolveTieBreakRequestDto
        {
            OrderedPredictionIds = orderedPredictionIds
        };
    }
}
