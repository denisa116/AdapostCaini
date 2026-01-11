namespace AdapostCaini.Maui.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnDogsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//dogs");
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Despre",
            "Adăpost de câini\n\nMAUI (mobil/desktop) + ASP.NET Core Web API.\nCRUD + validări + notificări pentru programări/adopții.",
            "OK");
    }
}
