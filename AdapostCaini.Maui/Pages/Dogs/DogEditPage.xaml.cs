using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Pages.Dogs;

public partial class DogEditPage : ContentPage
{
    public DogEditPage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var dog = (Dog)BindingContext;

        if (string.IsNullOrWhiteSpace(dog.Name))
        {
            await DisplayAlert("Validare", "Numele este obligatoriu.", "OK");
            return;
        }

        if (!int.TryParse(AgeEntry.Text, out var age) || age < 0 || age > 30)
        {
            await DisplayAlert("Validare", "Vârsta trebuie să fie între 0 și 30.", "OK");
            return;
        }
        dog.Age = age;

        if (!int.TryParse(StatusEntry.Text, out var status) || (status != 0 && status != 1))
        {
            await DisplayAlert("Validare", "Status trebuie să fie 0 sau 1.", "OK");
            return;
        }
        dog.Status = status;

        try
        {
            var isNew = dog.ID == 0;
            await App.Database.SaveDogAsync(dog, isNew);
            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var dog = (Dog)BindingContext;

        if (dog.ID == 0)
        {
            await Shell.Current.Navigation.PopAsync();
            return;
        }

        var ok = await DisplayAlert(
            "Confirmare",
            $"Câinele „{dog.Name}” are legături (adopții/fișe). Vrei să îl marchezi ca „Adoptat/Indisponibil”?",
            "Da",
            "Nu");

        if (!ok) return;

        try
        {
            dog.Status = 1;
            await App.Database.SaveDogAsync(dog, isNew: false);

            await DisplayAlert("OK", "Câinele a fost marcat ca indisponibil.", "OK");
            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

}
