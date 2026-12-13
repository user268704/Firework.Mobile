namespace Firework.Maui.Settings;

public class SettingsHandler
{
    public void Start(string settingsName, bool newValue)
    {
        switch (settingsName)
        {
            case "theme":
                ThemeChanged(newValue);
                return;
            case "autoConnect":
                AutoConnect(newValue);
                return;
        }
    }

    /// <param name="newValue">
    ///     true - темная тема
    ///     false - светлая тема
    /// </param>
    private void ThemeChanged(bool newValue)
    {
        var theme = newValue ? AppTheme.Dark : AppTheme.Light;

        Application.Current!.UserAppTheme = theme;
        Preferences.Set(PreferencesDefault.THEME, newValue ? "dark" : "light");
    }

    private void AutoConnect(bool newValue)
    {
        Preferences.Set(PreferencesDefault.AUTO_CONNECT, newValue);
    }
}
