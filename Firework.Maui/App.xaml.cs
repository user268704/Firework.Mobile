using Firework.Maui.Pages;
using Firework.Maui.Settings;

namespace Firework.Maui;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;

    public App(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        MainPage = GetMainPage();
    }

    protected override void OnStart()
    {
        MigrateThemeKey();

        var theme = Preferences.Get(PreferencesDefault.THEME, "light");

        Current.UserAppTheme = Enum.TryParse<AppTheme>(theme, true, out var appTheme)
            ? appTheme
            : AppTheme.Light;

        Preferences.Set(PreferencesDefault.DEFAULT_PORT, 5000);

        base.OnStart();
    }

    private Page GetMainPage()
    {
        // Если хост уже сохранён — LoadingPage сама подключится (асинхронно, с повтором/сменой хоста)
        if (!string.IsNullOrEmpty(Preferences.Get(PreferencesDefault.HOST, string.Empty)))
            return _serviceProvider.GetRequiredService<LoadingPage>();

        return _serviceProvider.GetRequiredService<ConnectionPage>();
    }

    /// <summary>
    /// Раньше тема сохранялась под ключом "Theme", а читалась по "theme".
    /// Переносим старое значение, чтобы у пользователей не сбросился выбор.
    /// </summary>
    private static void MigrateThemeKey()
    {
        const string legacyThemeKey = "Theme";

        if (Preferences.ContainsKey(legacyThemeKey))
        {
            if (!Preferences.ContainsKey(PreferencesDefault.THEME))
                Preferences.Set(PreferencesDefault.THEME, Preferences.Get(legacyThemeKey, "light"));

            Preferences.Remove(legacyThemeKey);
        }
    }
}
