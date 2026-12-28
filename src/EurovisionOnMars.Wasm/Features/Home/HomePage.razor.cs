using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace EurovisionOnMars.Wasm.Features.Home;

public partial class HomePage
{
    private string? newUsername;
    private string? existingUsername;
    private int? playerId;

    private async Task CreatePlayer()
    {
        if (string.IsNullOrEmpty(newUsername))
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            return;
        }

        var response = await Http.PostAsJsonAsync<string>("/api/players/", newUsername);
        if (response.IsSuccessStatusCode)
        {
            playerId = await response.Content.ReadFromJsonAsync<int>();
            Snackbar.Add("spiller opprettet", Severity.Success);
            Console.WriteLine($"Successfully created player with username: {newUsername}");
            NavigationManager.NavigateTo($"/stemmeskjema/{playerId}");
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            Snackbar.Add("brukernavnet er allerede i bruk", Severity.Error);
            Console.WriteLine($"Failed to create new player due to duplicate username");
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            Snackbar.Add("ugyldig brukernavn", Severity.Error);
            Console.WriteLine($"Failed to create new player due to invalid username");
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine($"Failed to create new player due to: {response.StatusCode}");
        }
    }

    private async Task GetPlayer()
    {
        if (string.IsNullOrEmpty(existingUsername))
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            return;
        }

        var response = await Http.GetAsync($"/api/players/{existingUsername}");
        if (response.IsSuccessStatusCode)
        {
            playerId = await response.Content.ReadFromJsonAsync<int>();
            Console.WriteLine($"Got existing player with username: {existingUsername}");
            NavigationManager.NavigateTo($"/stemmeskjema/{playerId}");
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Snackbar.Add("spilleren eksisterer ikke", Severity.Error);
            Console.WriteLine($"Failed to get existing player");
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            Snackbar.Add("ugyldig brukernavn", Severity.Error);
            Console.WriteLine($"Failed to get existing player due to invalid username");
        }
        else
        {
            Snackbar.Add("noe gikk galt, prøv igjen", Severity.Error);
            Console.WriteLine($"Failed to get existing player due to: {response.StatusCode}");
        }
    }

    private async Task HandleEnterNew(KeyboardEventArgs args)
    {
        if (args.Code == "Enter" || args.Code == "NumpadEnter")
        {
            await CreatePlayer();
        }
    }

    private async Task HandleEnterExisting(KeyboardEventArgs args)
    {
        if (args.Code == "Enter" || args.Code == "NumpadEnter")
        {
            await GetPlayer();
        }
    }
}
