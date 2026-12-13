using Firework.Maui.Pages.Components.SettingsComponent;
using Firework.Maui.Settings;

namespace Firework.Maui.Pages;

[XamlCompilation(XamlCompilationOptions.Compile)]
public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);

        SetSwitches();
        SetEntries();
    }

    private void SetEntries()
    {
        var endPoint = Preferences.Get(PreferencesDefault.HOST, string.Empty);
        EndPoint.SetText(endPoint);
    }

    private void SettingsChanged(object sender, ToggledEventArgs e)
    {
        var handler = new SettingsHandler();
        handler.Start(((CustomSwitch) sender).ElementName, e.Value);
    }

    private void SetSwitches()
    {
        AutoConnect.GetMainSwitch.IsToggled = Preferences.Get(PreferencesDefault.AUTO_CONNECT, false);
        Theme.GetMainSwitch.IsToggled = Application.Current?.UserAppTheme == AppTheme.Dark;
    }
}