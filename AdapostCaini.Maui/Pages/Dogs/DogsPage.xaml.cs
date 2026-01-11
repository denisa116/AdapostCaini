using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Pages.Dogs;

public partial class DogsPage : ContentPage
{
    public DogsPage()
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
            var dogs = await App.Database.GetDogsAsync();
            DogsCollection.ItemsSource = dogs.Where(d => d.Status == 0).ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new DogEditPage
        {
            BindingContext = new Dog
            {
                ArrivalDate = DateTime.Today,
                Status = 0
            }
        });
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection?.FirstOrDefault() as Dog;
        if (selected == null) return;

        DogsCollection.SelectedItem = null;

        await Shell.Current.Navigation.PushAsync(new DogEditPage
        {
            BindingContext = selected
        });
    }
}
