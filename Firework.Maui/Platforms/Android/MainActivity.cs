using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
using Microsoft.Maui.Platform;
using View = Android.Views.View;

namespace Firework.Maui;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    private View? _contentView;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // На Android 15+ (targetSdk 35) приложение принудительно рисуется edge-to-edge — под статус-баром
        // и вырезом камеры. Включаем этот режим явно на всех версиях и сами отступаем на безопасную область.
        WindowCompat.SetDecorFitsSystemWindows(Window!, false);

        // Разрешаем рисовать в области выреза и в альбомной ориентации — отступы ниже всё равно уберут контент оттуда
        if (OperatingSystem.IsAndroidVersionAtLeast(30))
            Window!.Attributes!.LayoutInDisplayCutoutMode = Android.Views.LayoutInDisplayCutoutMode.Always;
        else if (OperatingSystem.IsAndroidVersionAtLeast(28))
            Window!.Attributes!.LayoutInDisplayCutoutMode = Android.Views.LayoutInDisplayCutoutMode.ShortEdges;

        _contentView = FindViewById(Android.Resource.Id.Content);

        if (_contentView != null)
            ViewCompat.SetOnApplyWindowInsetsListener(_contentView, new SafeAreaInsetsListener());

        ApplySystemBarsTheme();

        if (Microsoft.Maui.Controls.Application.Current != null)
            Microsoft.Maui.Controls.Application.Current.RequestedThemeChanged += OnAppThemeChanged;
    }

    protected override void OnDestroy()
    {
        if (Microsoft.Maui.Controls.Application.Current != null)
            Microsoft.Maui.Controls.Application.Current.RequestedThemeChanged -= OnAppThemeChanged;

        base.OnDestroy();
    }

    private void OnAppThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        ApplySystemBarsTheme();
    }

    /// <summary>
    /// Под статус-баром и навигационной панелью теперь видна область отступа — красим её в фон приложения
    /// и подбираем цвет иконок системных панелей под тему.
    /// </summary>
    private void ApplySystemBarsTheme()
    {
        var app = Microsoft.Maui.Controls.Application.Current;

        if (app == null || _contentView == null || Window == null)
            return;

        bool isDark = app.RequestedTheme == AppTheme.Dark;
        string colorKey = isDark ? "DarkBackgroundColor" : "LightBackgroundColor";

        if (app.Resources.TryGetValue(colorKey, out var value) && value is Color color)
            _contentView.SetBackgroundColor(color.ToPlatform());

        var insetsController = WindowCompat.GetInsetsController(Window, Window.DecorView);
        insetsController.AppearanceLightStatusBars = !isDark;
        insetsController.AppearanceLightNavigationBars = !isDark;
    }

    private sealed class SafeAreaInsetsListener : Java.Lang.Object, IOnApplyWindowInsetsListener
    {
        public WindowInsetsCompat OnApplyWindowInsets(View view, WindowInsetsCompat insets)
        {
            var safe = insets.GetInsets(WindowInsetsCompat.Type.SystemBars() | WindowInsetsCompat.Type.DisplayCutout());
            var ime = insets.GetInsets(WindowInsetsCompat.Type.Ime());

            // Снизу учитываем и клавиатуру: в edge-to-edge adjustResize сам больше не срабатывает
            view.SetPadding(safe.Left, safe.Top, safe.Right, Math.Max(safe.Bottom, ime.Bottom));

            return WindowInsetsCompat.Consumed;
        }
    }
}
