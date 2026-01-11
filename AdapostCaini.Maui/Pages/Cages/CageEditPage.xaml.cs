using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Pages.Cages;

public partial class CageEditPage : ContentPage
{
    public CageEditPage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var cage = (Cage)BindingContext;

        // VALIDARE
        if (string.IsNullOrWhiteSpace(cage.Code))
        {
            await DisplayAlert("Validare", "Codul cuștii este obligatoriu.", "OK");
            return;
        }

        if (!int.TryParse(CapEntry.Text, out var cap) || cap < 1 || cap > 20)
        {
            await DisplayAlert("Validare", "Capacitatea trebuie să fie între 1 și 20.", "OK");
            return;
        }
        cage.Capacity = cap;

        try
        {
            var isNew = cage.ID == 0;
            await App.Database.SaveCageAsync(cage, isNew);
            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var cage = (Cage)BindingContext;

        if (cage.ID == 0)
        {
            await Shell.Current.Navigation.PopAsync();
            return;
        }

        var ok = await DisplayAlert("Confirmare", $"Ștergi cușca „{cage.Code}”?", "Da", "Nu");
        if (!ok) return;

        try
        {
            await App.Database.DeleteCageAsync(cage.ID);
            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Nu se poate șterge", ex.Message, "OK");
        }
    }
}
