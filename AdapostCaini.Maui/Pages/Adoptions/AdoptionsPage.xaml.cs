using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Pages.Adoptions;

public partial class AdoptionsPage : ContentPage
{
    public AdoptionsPage()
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
            var list = await App.Database.GetAdoptionsAsync();
            AdoptionsCollection.ItemsSource = list;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new AdoptionEditPage
        {
            BindingContext = new Adoption
            {
                AdoptionDate = DateTime.Today.AddDays(2)
            }
        });
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection?.FirstOrDefault() as Adoption;
        if (selected == null) return;

        AdoptionsCollection.SelectedItem = null;

        await Shell.Current.Navigation.PushAsync(new AdoptionEditPage
        {
            BindingContext = selected
        });
    }
}
