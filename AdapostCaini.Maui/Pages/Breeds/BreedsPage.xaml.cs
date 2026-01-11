using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Pages.Breeds;

public partial class BreedsPage : ContentPage
{
    public BreedsPage()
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
            var breeds = await App.Database.GetBreedsAsync();
            BreedsCollection.ItemsSource = breeds;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new BreedEditPage
        {
            BindingContext = new Breed()
        });
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection?.FirstOrDefault() as Breed;
        if (selected == null) return;

        BreedsCollection.SelectedItem = null;

        await Shell.Current.Navigation.PushAsync(new BreedEditPage
        {
            BindingContext = selected
        });
    }
}
