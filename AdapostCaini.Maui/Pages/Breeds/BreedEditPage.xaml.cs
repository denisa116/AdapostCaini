using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Pages.Breeds;

public partial class BreedEditPage : ContentPage
{
    public BreedEditPage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var breed = (Breed)BindingContext;

        if (string.IsNullOrWhiteSpace(breed.Name))
        {
            await DisplayAlert("Validare", "Numele rasei este obligatoriu.", "OK");
            return;
        }

        try
        {
            var isNew = breed.ID == 0;
            await App.Database.SaveBreedAsync(breed, isNew);
            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var breed = (Breed)BindingContext;

        if (breed.ID == 0)
        {
            await Shell.Current.Navigation.PopAsync();
            return;
        }

        var ok = await DisplayAlert("Confirmare", $"Ștergi rasa „{breed.Name}”?", "Da", "Nu");
        if (!ok) return;

        try
        {
            await App.Database.DeleteBreedAsync(breed.ID);
            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Nu se poate șterge", ex.Message, "OK");
        }
    }
}
