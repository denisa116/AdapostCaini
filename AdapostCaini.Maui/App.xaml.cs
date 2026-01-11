using AdapostCaini.Maui.Data;

namespace AdapostCaini.Maui;

public partial class App : Application
{
    public static ShelterDatabase Database { get; private set; } = null!;

    public App()
    {
        InitializeComponent();

        Database = new ShelterDatabase(new RestService());

        MainPage = new AppShell();
    }
}
