using System.Net.Http.Json;
using EurovisionOnMars.Dto.Countries;
using MudBlazor;

namespace EurovisionOnMars.Wasm.Features.ManageGame;

public partial class ManageGamePage
{
    public List<CountryDto> Countries = new ();
    private CountryDto? selectedCountry;
    private int? updatedRank;
    private bool disableAddButton = false;

    protected override async Task OnInitializedAsync()
    {
        await FetchCountries();
    }

    private async Task UpdateRank(CountryDto country)
    {
        if (updatedRank == null)
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine("Rank is null");
            return;
        }

        var response = await Http.PatchAsJsonAsync<int>($"/api/countries/{country.Id}/rank", (int)updatedRank!);
        if (response.IsSuccessStatusCode)
        {
            country.ActualRank = (int)updatedRank!;
            Snackbar.Add("resultat lagret", Severity.Success);
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine($"Failed to update country due to: {response.StatusCode}");
        }
    } 

    private async Task FetchCountries()
    {
        var response = await Http.GetAsync("/api/countries");
        if (response.IsSuccessStatusCode)
        {
            Countries = await response.Content.ReadFromJsonAsync<List<CountryDto>>();
            disableAddButton = Countries != null && Countries.Count() == 26;
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine("Failed to get countries");
        }
    }

    private void SetUpdatedRank(object country)
    {
        updatedRank = ((CountryDto)country).ActualRank;
    }

    private async Task CreateCountry()
    {
        var dialogResponse = await DialogService.ShowAsync<NewCountryDialog>("legg til nytt land");
        var dialogResult = await dialogResponse.Result;
        if (!dialogResult.Canceled)
        {
            var newCountry = dialogResult.Data as CountryDto;
            if (newCountry != null)
            {
                Countries.Add(newCountry);
                StateHasChanged();
            }
        }
    }

    private async Task CalculateResult()
    {
        var response = await Http.PostAsync("/api/game-results/calculate", null);
        if (response.IsSuccessStatusCode)
        {
            Snackbar.Add("kalkulering av resultat var vellykket", Severity.Success);
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine("Failed to calculate results");
        }
    }
}
