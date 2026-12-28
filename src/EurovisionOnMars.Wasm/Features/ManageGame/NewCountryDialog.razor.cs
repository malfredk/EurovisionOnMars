using System.Net.Http.Json;
using EurovisionOnMars.Dto.Countries;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace EurovisionOnMars.Wasm.Features.ManageGame;

public partial class NewCountryDialog
{
    [CascadingParameter] IMudDialogInstance Dialog { get; set; }

    private int? number;
    private string? name;

    private void Cancel()
    {
        Dialog.Cancel();
    }

    private async Task CreateCountry()
    {
        var countryRequest = CreateRequest();
        if (countryRequest is null)
        {
            return;
        }

        var response = await Http.PostAsJsonAsync<NewCountryRequestDto>("/api/countries/", countryRequest);
        if (response.IsSuccessStatusCode)
        {
            var country = await response.Content.ReadFromJsonAsync<CountryDto>();
            Snackbar.Add("land opprettet", Severity.Success);
            Console.WriteLine($"Successfully created country with id: {country.Id}");
            Dialog.Close(DialogResult.Ok(country));
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            Snackbar.Add("ugyldig land", Severity.Error);
            Console.WriteLine($"Failed to create country");
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine($"Failed to create country due to: {response.StatusCode}");
        }
    }

    private NewCountryRequestDto? CreateRequest()
    {
        if (number == null || name == null)
        {
            Snackbar.Add("navn og nummer er obligatorisk", Severity.Error);
            return null;
        }

        return new NewCountryRequestDto
        {
            Number = (int)number!,
            Name = name!
        };
    }
}
