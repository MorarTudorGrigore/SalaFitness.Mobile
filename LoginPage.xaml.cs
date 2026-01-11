using System.Net.Http.Json;
using SalaFitness.Mobile.Models;

namespace SalaFitness.Mobile;

public partial class LoginPage : ContentPage
{
    public static string LoggedInUser = "";

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Eroare", "Te rugăm să completezi toate câmpurile.", "OK");
            return;
        }

        LoadingIndicator.IsRunning = true;

        try
        {
            var client = new HttpClient();

            string apiUrl = "http://10.0.2.2:5056/api/accounts/login";

            var loginData = new
            {
                Username = UsernameEntry.Text,
                Password = PasswordEntry.Text
            };

            var response = await client.PostAsJsonAsync(apiUrl, loginData);

            if (response.IsSuccessStatusCode)
            {
                LoggedInUser = UsernameEntry.Text;

                await DisplayAlert("Succes", "Te-ai conectat la baza de date!", "OK");

                Application.Current.MainPage = new NavigationPage(new MainPage());
            }
            else
            {
                await DisplayAlert("Eșuat", "Nume sau parolă greșită.", "Încearcă din nou");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare Conexiune", $"Nu pot contacta serverul la 5056.\nDetalii: {ex.Message}", "OK");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
        }
    }
}