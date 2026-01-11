using SalaFitness.Mobile.Models;
using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace SalaFitness.Mobile;

public partial class MainPage : ContentPage
{
    public ObservableCollection<AppointmentData> Appointments { get; set; }

    public MainPage()
    {
        InitializeComponent();
        Appointments = new ObservableCollection<AppointmentData>();
        AppointmentsView.ItemsSource = Appointments;
    }

    public async void OnAddAppointmentClicked(object sender, EventArgs e)
    {
        DateTime dataAleasa = AppointmentDatePicker.Date + AppointmentTimePicker.Time;

        if (dataAleasa < DateTime.Now)
        {
            await DisplayAlert("Eroare", "Data este în trecut!", "OK");
            return;
        }

        LoadingIndicator.IsRunning = true;

        try
        {
            var client = new HttpClient();
            string url = "http://10.0.2.2:5056/api/appointments/create";

            var dateDeTrimis = new
            {
                Date = dataAleasa,
                Username = "UserMobile"
            };

            var response = await client.PostAsJsonAsync(url, dateDeTrimis);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Succes", "Programarea a apărut pe Site!", "OK");

                Appointments.Add(new AppointmentData
                {
                    MemberName = "Eu (Mobile)",
                    Details = $"Data: {dataAleasa:dd/MM HH:mm}"
                });
            }
            else
            {
                await DisplayAlert("Eroare", "Serverul a refuzat programarea.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", "Nu merge serverul Web. Este pornit?", "OK");
        }
    }
    public class AppointmentData
{
    public string MemberName { get; set; }
    public string Details { get; set; }
}