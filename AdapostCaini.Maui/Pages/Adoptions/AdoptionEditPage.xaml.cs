using AdapostCaini.Maui.Models;
using AdapostCaini.Maui.Services;

namespace AdapostCaini.Maui.Pages.Adoptions;

public partial class AdoptionEditPage : ContentPage
{
    private List<Dog> _dogs = new();

    public AdoptionEditPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            _dogs = await App.Database.GetDogsAsync();

            _dogs = _dogs.Where(d => d.Status == 0).ToList();

            DogPicker.ItemsSource = _dogs;

            var adoption = (Adoption)BindingContext;

            AdoptionDatePicker.Date = adoption.AdoptionDate == default
                ? DateTime.Today.AddDays(2)
                : adoption.AdoptionDate;

            NotesEntry.Text = adoption.Notes ?? "";

            if (adoption.DogID.HasValue)
            {
                var selected = _dogs.FirstOrDefault(d => d.ID == adoption.DogID.Value);
                if (selected != null)
                    DogPicker.SelectedItem = selected;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var adoption = (Adoption)BindingContext;

        var selectedDog = DogPicker.SelectedItem as Dog;
        if (selectedDog == null)
        {
            await DisplayAlert("Validare", "Selectează un câine.", "OK");
            return;
        }

        adoption.DogID = selectedDog.ID;

        adoption.AdopterID = null;

        adoption.AdoptionDate = AdoptionDatePicker.Date;
        adoption.Notes = NotesEntry.Text;

        if (adoption.AdoptionDate.Date < DateTime.Today.AddDays(-1))
        {
            await DisplayAlert("Validare", "Data adopției nu poate fi prea în trecut.", "OK");
            return;
        }

        try
        {
            await NotificationService.ScheduleOneDayBeforeAsync(
                title: "Reminder adopție",
                message: $"Mâine este o adopție pentru câinele: {selectedDog.Name} (ID: {selectedDog.ID}).",
                eventTime: adoption.AdoptionDate
            );
        }
        catch
        {
            // nu blocăm salvarea
        }

    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var adoption = (Adoption)BindingContext;

        if (adoption.ID == 0)
        {
            await Shell.Current.Navigation.PopAsync();
            return;
        }

        var ok = await DisplayAlert("Confirmare", "Ștergi această adopție?", "Da", "Nu");
        if (!ok) return;

        try
        {
            await App.Database.DeleteAdoptionAsync(adoption.ID);
            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }
}
