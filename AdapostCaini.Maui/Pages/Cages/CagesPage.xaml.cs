using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Pages.Cages;

public partial class CagesPage : ContentPage
{
    public CagesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        try
        {
            var cages = await App.Database.GetCagesAsync();
            CagesCollection.ItemsSource = cages;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new CageEditPage
        {
            BindingContext = new Cage()
        });
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection?.FirstOrDefault() as Cage;
        if (selected == null) return;

        CagesCollection.SelectedItem = null;

        await Shell.Current.Navigation.PushAsync(new CageEditPage
        {
            BindingContext = selected
        });
    }
}
